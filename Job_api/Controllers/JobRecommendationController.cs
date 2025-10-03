using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Data;
using Job_api.Models;
using Job_api.Data;

namespace Job_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnhancedJobRecommendationController : ControllerBase
    {
        private readonly MYcontext _context;
        private readonly MLContext _mlContext;
        private ITransformer _model;
        private const string ModelPath = "EnhancedJobMatchModel.zip";

        // أوزان المعايير المحدثة
        private readonly Dictionary<string, float> _featureWeights = new()
        {
            ["TypeWork"] = 0.25f,    // نوع العمل
            ["Location"] = 0.2f,      // الموقع
            ["Special"] = 0.15f,      // التخصص
            ["JobTitle"] = 0.25f,     // مطابقة اسم الوظيفة مع الخبرات
            ["Experience"] = 0.15f    // مطابقة مدة الخبرة
        };

        // قاموس تحويل الخبرة النصية إلى سنوات
        private readonly Dictionary<string, int> _experienceConversion = new()
        {
            ["سنة"] = 1,
            ["سنة واحدة"] = 1,
            ["عام"] = 1,
            ["عام واحد"] = 1,
            ["سنتين"] = 2,
            ["عامين"] = 2,
            ["ثلاث سنوات"] = 3,
            ["ثلاثة أعوام"] = 3,
            ["أربع سنوات"] = 4,
            ["أربعة أعوام"] = 4,
            ["خمس سنوات"] = 5,
            ["خمسة أعوام"] = 5,
            ["ست سنوات"] = 6,
            ["ستة أعوام"] = 6,
            ["سبع سنوات"] = 7,
            ["سبعة أعوام"] = 7,
            ["ثماني سنوات"] = 8,
            ["ثمانية أعوام"] = 8,
            ["تسع سنوات"] = 9,
            ["تسعة أعوام"] = 9,
            ["عشر سنوات"] = 10,
            ["عشرة أعوام"] = 10
        };

        // مرادفات مصطلحات الوظائف
        private readonly Dictionary<string, string[]> _jobSynonyms = new()
        {
            ["مطور"] = new[] { "مبرمج", "مهندس برمجيات", "برمج" },
            ["فلاتر"] = new[] { "flutter", "تطوير متعدد المنصات" },
            ["واجهة"] = new[] { "واجهات", "واجهه", "واجهة مستخدم", "ui" },
            ["قواعد"] = new[] { "بيانات", "داتابيز", "داتا", "database" }
        };

        public EnhancedJobRecommendationController(MYcontext context)
        {
            _context = context;
            _mlContext = new MLContext(seed: 1);//// يُنشئ كائنًا من مكتبة ML.NET لتنفيذ عمليات الذكاء الاصطناعي.
            InitializeModel();//تحميل النموذج المدرَّب
        }

        [HttpGet("recommend/{searcherId}")]
        public async Task<ActionResult<IEnumerable<JobRecommendationDto>>> GetRecommendedJobs(int searcherId)
        {
            try
            {
                var searcher = await _context.Searchers
                    .Include(s => s.Expier_Us)
                    .ThenInclude(eu => eu.Experience)//جلب تفاصيل كل خبرة
                    .FirstOrDefaultAsync(s => s.Id == searcherId);

                if (searcher == null) return NotFound("الباحث غير موجود");

                var allJobs = await _context.Job_advertisements.ToListAsync();
                var searcherExperiences = searcher.Expier_Us?
                    .Select(eu => eu.Experience)//تحويل كل Expier_Us إلى Experience
                    .Where(e => e != null)
                    .ToList();

                var recommendedJobs = allJobs.Select(job =>//تنفيذ كود لكل وظيفة
                {
                    var similarities = new Dictionary<string, float>  //لتخزين درجات التطابق لكل معيار:
                    {
                        ["TypeWork"] = CalculateTypeWorkSimilarity(searcher.Type_work_hours, job.Permanence_type),
                        ["Location"] = CalculateLocationSimilarity(searcher.Location, job.Location),
                        ["Special"] = CalculateSpecialSimilarity(searcher.Special, job.Special),
                        ["JobTitle"] = CalculateJobTitleSimilarity(searcherExperiences, job.Name_job),
                        ["Experience"] = CalculateExperienceSimilarity(searcherExperiences, job.Period_Exper)
                    };

                    var matchScore = CalculateFinalScore(similarities); //حساب النتيجة النهائية: تجمع درجات التطابق مع أوزانها

                    return new JobRecommendationDto
                    {
                        Job = job,
                        MatchPercentage = Math.Round(matchScore * 100, 2),
                        SimilarityDetails = similarities,
                        MatchingExperience = GetBestMatchingExperience(searcherExperiences, job)
                    };
                })
                .OrderByDescending(x => x.MatchPercentage)
                .Take(20) 
                .ToList();

                return Ok(recommendedJobs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"حدث خطأ داخلي: {ex.Message}");
            }
        }


        [HttpGet("GetRecommendedApplicantsByCompany/{companyId}")]
        public async Task<IActionResult> GetRecommendedApplicantsByCompany(int companyId)
        {
            try
            {
                // جلب جميع طلبات التقدم للوظائف الخاصة بالشركة مع معلومات الوظيفة والباحث
                var orders = await _context.Orders
                    .Include(o => o.Job_advertisement)
                    .Include(o => o.Searcher)
                        .ThenInclude(s => s.Expier_Us)
                            .ThenInclude(eu => eu.Experience)
                    .Where(o => o.Job_advertisement.CompanyId == companyId)
                    .ToListAsync();

                var recommendedApplicants = orders.Select(order =>
                {
                    var searcher = order.Searcher;
                    var job = order.Job_advertisement;
                    var searcherExperiences = searcher.Expier_Us?
                        .Select(eu => eu.Experience)
                        .Where(e => e != null)
                        .ToList();

                    var similarities = new Dictionary<string, float>
                    {
                        ["TypeWork"] = CalculateTypeWorkSimilarity(searcher.Type_work_hours, job.Permanence_type),
                        ["Location"] = CalculateLocationSimilarity(searcher.Location, job.Location),
                        ["Special"] = CalculateSpecialSimilarity(searcher.Special, job.Special),
                        ["JobTitle"] = CalculateJobTitleSimilarity(searcherExperiences, job.Name_job),
                        ["Experience"] = CalculateExperienceSimilarity(searcherExperiences, job.Period_Exper)
                    };

                    var matchScore = CalculateFinalScore(similarities);

                    return new
                    {
                        OrderId = order.Id,
                        order.Recept_data,
                        order.Present_data,
                        order.Number_Present,
                        order.Statuse,
                        order.Accept,
                        order.Un_Accept,
                        order.Time,
                        order.Job_advertisementId,
                        job.Name_job,
                        order.SearcherId,
                        searcher.Full_name,
                        MatchPercentage = Math.Round(matchScore * 100, 2),
                        SimilarityDetails = similarities,
                        MatchingExperience = GetBestMatchingExperience(searcherExperiences, job),
                        JobTitle = job.Name_job,
                       
                    };
                })
                .OrderByDescending(x => x.MatchPercentage)
                .ToList();

                return Ok(recommendedApplicants);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "حدث خطأ أثناء جلب البيانات: " + ex.Message);
            }
        }
        //الدالة GetBestMatchingExperience هي أذكى جزء في نظام التوصية، حيث تقوم بـ:
        private ExperienceMatchDto GetBestMatchingExperience(List<Experience> experiences, Job_advertisement job)
        {
            if (experiences == null || !experiences.Any()) return null;//التحقق من وجود خبرات:

            var bestMatch = experiences
                .Select(exp => new
                {
                    Experience = exp,//لكل خبرة (exp) في قائمة خبرات الباحث
                    TitleScore = CalculateEnhancedTextSimilarity(exp.Type_Exper, job.Name_job),//درجة تشابه عنوان الخبرة مع عنوان الوظيفة (مثال: "مطور ويب" vs "مبرمج مواقع")
                    DurationScore = CalculateExperienceDurationMatch(exp.Name_Exper, job.Period_Exper)
                })
                .OrderByDescending(x => x.TitleScore * 0.7 + x.DurationScore * 0.3)//حساب الدرجة المركبة:
                .First();//اختيار الأفضل:

            return new ExperienceMatchDto
            {
                CompanyName = bestMatch.Experience.Name_comp,
                ExperienceTitle = bestMatch.Experience.Type_Exper,
                Duration = bestMatch.Experience.Name_Exper,
                TitleMatchScore = Math.Round(bestMatch.TitleScore * 100, 2),
                DurationMatchScore = Math.Round(bestMatch.DurationScore * 100, 2)
            };
        }
        //حساب درجة التطابق بين نوع العمل الذي يفضله الباحث 
        private float CalculateTypeWorkSimilarity(string searcherType, string jobType)
        {
            if (string.IsNullOrEmpty(searcherType)) return 0;
            if (string.IsNullOrEmpty(jobType)) return 0;//إذا كان أي من القيم فارغاً، تكون درجة التطابق = 0

            var searcherTypes = searcherType.Split(',').Select(t => t.Trim()).ToList();//تقسيم القيم إلى قوائم:
            var jobTypes = jobType.Split(',').Select(t => t.Trim()).ToList();

            var intersection = searcherTypes.Intersect(jobTypes).Count();//عدد العناصر المشتركة
            var union = searcherTypes.Union(jobTypes).Count();

            return union == 0 ? 0 : (float)intersection / union;
        }



        //حساب درجة التطابق بين موقع الباحث وموقع الوظيفة
        private float CalculateLocationSimilarity(string searcherLoc, string jobLoc)
        {
            if (string.IsNullOrEmpty(searcherLoc)) return 0; //إذا كان أي من الموقعين غير محدد، تكون درجة التطابق = 0
            if (string.IsNullOrEmpty(jobLoc)) return 0;

            searcherLoc = NormalizeText(searcherLoc);//توحيد صيغة النصوص:
            jobLoc = NormalizeText(jobLoc);

            var majorCities = new Dictionary<string, string[]> //إزالة التشكيل والفراغات الزائدة وتحويل الأحرف إلى صيغة موحدة
            {
                ["صنعاء"] = new[] { "العاصمة", "أمانة العاصمة" },
                ["الرياض"] = new[] { "منطقة الرياض" },
                ["جدة"] = new[] { "محافظة جدة" }
            };

            if (searcherLoc == jobLoc) return 1.0f;

            foreach (var city in majorCities) //إذا كان كلا الموقعين يشيران لنفس المدينة (حتى لو بأسماء مختلفة)
            {
                if ((city.Key == searcherLoc || city.Value.Contains(searcherLoc)) &&
                    (city.Key == jobLoc || city.Value.Contains(jobLoc)))
                {
                    return 0.9f;
                }
            }

            return CalculateTextSimilarity(searcherLoc, jobLoc);//تحسب درجة تشابه نصية عامة بين الموقعين
        }

        private float CalculateSpecialSimilarity(string searcherSpecial, string jobSpecial)
        {
            if (string.IsNullOrEmpty(searcherSpecial)) return 0;
            if (string.IsNullOrEmpty(jobSpecial)) return 0;

            searcherSpecial = NormalizeSpecialization(searcherSpecial);
            jobSpecial = NormalizeSpecialization(jobSpecial);

            return CalculateEnhancedTextSimilarity(searcherSpecial, jobSpecial);
        }
        //الوظيفة: حساب درجة التشابه بين خبرات الباحث وعنوان الوظيفة
        private float CalculateJobTitleSimilarity(List<Experience> experiences, string jobTitle)
        {
            if (experiences == null || !experiences.Any()) return 0;
            if (string.IsNullOrEmpty(jobTitle)) return 0;

            jobTitle = NormalizeText(jobTitle);
            var maxSimilarity = experiences.Max(exp =>//يبحث عن أعلى قيمة تشابه بين جميع خبرات الباحث والعنوان
            {
                if (string.IsNullOrEmpty(exp?.Type_Exper)) return 0;
                var expTitle = NormalizeText(exp.Type_Exper);
                return CalculateEnhancedTextSimilarity(expTitle, jobTitle);//حساب التشابه المعزز بين عنوان الخبرة وعنوان الوظيفة
            });

            return maxSimilarity;
        }

        private float CalculateExperienceSimilarity(List<Experience> experiences, string requiredExperience)
        {
            if (experiences == null || !experiences.Any()) return 0;
            if (string.IsNullOrEmpty(requiredExperience)) return 0;

            var maxScore = experiences.Max(exp =>
            {
                if (string.IsNullOrEmpty(exp?.Name_Exper)) return 0;
                return CalculateExperienceDurationMatch(exp.Name_Exper, requiredExperience);
            });

            return maxScore;
        }
        //حساب تطابق مدة الخبرة
        private float CalculateExperienceDurationMatch(string actualExperience, string requiredExperience)
        {
            int actualYears = ConvertExperienceToYears(actualExperience);
            int requiredYears = ConvertExperienceToYears(requiredExperience);

            if (requiredYears == 0) return 1.0f;  // إذا لم يكن هناك شرط لمدة الخبرة
            if (actualYears >= requiredYears) return 1.0f;   // إذا كانت خبرة الباحث تساوي أو تزيد عن المطلوب

            float ratio = (float)actualYears / requiredYears; //إذا كانت الخبرة أقل → تعطي نسبة
            return ratio * 0.8f;
        }
        //تحويل نص الخبرة
        private int ConvertExperienceToYears(string experienceText)
        {
            if (string.IsNullOrWhiteSpace(experienceText)) return 0;//إذا كان النص فارغاً أو مسافة بيضاء، ترجع 0

            experienceText = NormalizeText(experienceText);//تحويل النص إلى صيغة موحدة (إزالة التشكيل، التحويل لحروف صغيرة، إلخ)

            // البحث في قاموس التحويل
            foreach (var entry in _experienceConversion)
            {
                if (experienceText.Contains(entry.Key))
                {
                    return entry.Value;
                }
            }

            // محاولة استخراج رقم من النص
            var match = Regex.Match(experienceText, @"\d+"); //استخراج الأرقام إذا فشل البحث في القاموس:
            if (match.Success && int.TryParse(match.Value, out int years)) //يحاول إيجاد أي تسلسل رقمي في النص   مثال: "3 سنوات وخمسة أشهر


            {
                return years;
            }

            return 0;
        }
        //حساب تشابه النصوص
        private float CalculateTextSimilarity(string text1, string text2)
        {
            if (string.IsNullOrWhiteSpace(text1) || string.IsNullOrWhiteSpace(text2))
                return 0;
            //// 2. توحيد صيغة النصوص
            text1 = NormalizeText(text1);
            text2 = NormalizeText(text2);

            if (text1 == text2) return 1.0f;//ذا كانت النصوص متطابقة بعد التوحيد

            //تقسيم النصوص إلى كلمات
            var words1 = TokenizeText(text1);
            var words2 = TokenizeText(text2);

            if (words1.Count == 0 || words2.Count == 0) return 0;

            var allWords = words1.Union(words2).Distinct().ToList();
            var vector1 = allWords.Select(word => words1.Count(w => w == word)).ToArray();
            var vector2 = allWords.Select(word => words2.Count(w => w == word)).ToArray();
            //  حساب التشابه باستخدام جيب التمام (Cosine Similarity) هو أداة رياضية تُستخدم في أنظمة الذكاء
            float dotProduct = 0, mag1 = 0, mag2 = 0;
            for (int i = 0; i < allWords.Count; i++)
            {
                dotProduct += vector1[i] * vector2[i];
                mag1 += vector1[i] * vector1[i];
                mag2 += vector2[i] * vector2[i];
            }

            mag1 = MathF.Sqrt(mag1);
            mag2 = MathF.Sqrt(mag2);

            return mag1 == 0 || mag2 == 0 ? 0 : dotProduct / (mag1 * mag2);
        }
        //الدور: حساب مقاييس التشابه بين المتجهين
        private float CalculateEnhancedTextSimilarity(string text1, string text2)
        {
            if (string.IsNullOrWhiteSpace(text1) || string.IsNullOrWhiteSpace(text2))
                return 0;

            text1 = NormalizeArabicText(text1);
            text2 = NormalizeArabicText(text2);

            if (text1 == text2) return 1.0f;
            // تقسيم النص إلى كلمات
            var words1 = TokenizeArabicText(text1);
            var words2 = TokenizeArabicText(text2);

            if (words1.Count == 0 || words2.Count == 0) return 0;

            // توسيع القائمة لتشمل المرادفات
            var allWords = new HashSet<string>(words1.Union(words2));// تجميع كل الكلمات الفريدة من النصين معًا
            //HashSet: تخزين الكلمات بدون تكرار

            foreach (var word in words1.Union(words2))
            {
                if (_jobSynonyms.TryGetValue(word, out var synonyms))
                {
                    foreach (var syn in synonyms)
                    {
                        allWords.Add(syn);//إذا وجدت مرادفات، يتم إضافتها إلى allWords
                    }
                }
            }

            // إنشاء متجهات مع مراعاة المرادفات
            var vector1 = allWords.Select(word =>
                words1.Contains(word) || (_jobSynonyms.TryGetValue(word, out var s1) && s1.Intersect(words1).Any()) ? 1 : 0)
                .ToArray();

            var vector2 = allWords.Select(word =>
                words2.Contains(word) || (_jobSynonyms.TryGetValue(word, out var s2) && s2.Intersect(words2).Any()) ? 1 : 0)
                .ToArray();
            //حساب الضرب النقطي والمقادير:
            float dotProduct = 0, mag1 = 0, mag2 = 0;
            for (int i = 0; i < allWords.Count; i++)
            {
                dotProduct += vector1[i] * vector2[i];
                mag1 += vector1[i] * vector1[i];
                mag2 += vector2[i] * vector2[i];
            }

            mag1 = MathF.Sqrt(mag1);
            mag2 = MathF.Sqrt(mag2);

            return mag1 == 0 || mag2 == 0 ? 0 : dotProduct / (mag1 * mag2);
        }

        private List<string> TokenizeText(string text)
        {
            return Regex.Split(text, @"\W+")
                .Where(word => word.Length > 2)
                .Select(word => word.ToLower())
                .ToList();
        }

        private List<string> TokenizeArabicText(string text)
        {
            return Regex.Split(text, @"\s+")
                .Where(word => word.Length > 2)
                .Select(word =>
                {
                    if (word.StartsWith("ال")) word = word[2..];
                    if (word.StartsWith("وال")) word = word[3..];
                    if (word.EndsWith("ة")) word = word[..^1];
                    return word;
                })
                .Where(word => !string.IsNullOrWhiteSpace(word))
                .ToList();
        }
        // هي القلب الرياضي لنظام التوصية بالاوزان
        private float CalculateFinalScore(Dictionary<string, float> similarities)
        {
            return _featureWeights.Sum(kv => kv.Value * similarities[kv.Key]);
        }

        private string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            text = Regex.Replace(text, @"[\u064B-\u065F]", "");
            text = Regex.Replace(text, @"[،؛._-]", " ");
            return text.Trim().ToLower();
        }

        private string NormalizeArabicText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";

            text = Regex.Replace(text, @"[\u064B-\u065F]", "");
            text = text.Replace("أ", "ا")
                     .Replace("إ", "ا")
                     .Replace("آ", "ا")
                     .Replace("ة", "ه");
            text = Regex.Replace(text, @"[^\w\u0600-\u06FF]", " ");
            return text.Trim().ToLower();
        }

        private string NormalizeSpecialization(string spec)
        {
            if (string.IsNullOrWhiteSpace(spec)) return "";

            var techKeywords = new[] { "it", "برمجة", "شبكات", "سوفت وير", "ذكاء" };
            return techKeywords.Any(k => spec.Contains(k, StringComparison.OrdinalIgnoreCase))
                ? "تكنولوجيا المعلومات"
                : spec;
        }

        private void InitializeModel()
        {
            try
            {
                if (System.IO.File.Exists(ModelPath))
                {
                    _model = _mlContext.Model.Load(ModelPath, out _);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading model: {ex.Message}");
                _model = null;
            }
        }
    }

    public class JobRecommendationDto
    {
        public Job_advertisement Job { get; set; }
        public double MatchPercentage { get; set; }
        public Dictionary<string, float> SimilarityDetails { get; set; }
        public ExperienceMatchDto MatchingExperience { get; set; }
    }

    public class ExperienceMatchDto
    {
        public string CompanyName { get; set; }
        public string ExperienceTitle { get; set; }
        public string Duration { get; set; }
        public double TitleMatchScore { get; set; }
        public double DurationMatchScore { get; set; }
    }
}



//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.ML;
//using Microsoft.ML.Data;
//using Job_api.Models;
//using System.Text.RegularExpressions;
//using Job_api.Data;

//namespace Job_api.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class EnhancedJobRecommendationController : ControllerBase
//    {
//        private readonly MYcontext _context;
//        private readonly MLContext _mlContext;
//        private ITransformer _model;
//        private const string ModelPath = "EnhancedJobMatchModel.zip";

//        // أوزان المعايير
//        private readonly Dictionary<string, float> _featureWeights = new()
//        {
//            ["TypeWork"] = 0.4f,
//            ["Location"] = 0.35f,
//            ["Special"] = 0.25f
//        };

//        public EnhancedJobRecommendationController(MYcontext context)
//        {
//            _context = context;
//            _mlContext = new MLContext(seed: 1);
//            InitializeModel();
//        }

//        [HttpGet("recommend/{searcherId}")]
//        public async Task<ActionResult<IEnumerable<JobRecommendationDto>>> GetRecommendedJobs(int searcherId)
//        {
//            var searcher = await _context.Searchers.FindAsync(searcherId);
//            if (searcher == null) return NotFound("الباحث غير موجود");

//            var allJobs = await _context.Job_advertisements.ToListAsync();

//            var recommendedJobs = allJobs.Select(job =>
//            {
//                // حساب التشابه لكل حقل
//                var similarities = new Dictionary<string, float>
//                {
//                    ["TypeWork"] = CalculateTypeWorkSimilarity(searcher.Type_work_hours, job.Permanence_type),
//                    ["Location"] = CalculateLocationSimilarity(searcher.Location, job.Location),
//                    ["Special"] = CalculateSpecialSimilarity(searcher.Special, job.Special)
//                };

//                // حساب النتيجة النهائية
//                var matchScore = CalculateFinalScore(similarities);

//                return new JobRecommendationDto
//                {
//                    Job = job,
//                    MatchPercentage = Math.Round(matchScore * 100, 2),
//                    SimilarityDetails = similarities
//                };
//            })
//            .OrderByDescending(x => x.MatchPercentage)
//            .ToList();

//            return Ok(recommendedJobs);
//        }

//        private float CalculateTypeWorkSimilarity(string searcherType, string jobType)
//        {
//            if (string.IsNullOrEmpty(searcherType)) return 0;
//            if (string.IsNullOrEmpty(jobType)) return 0;

//            // تقسيم الأنواع إلى قوائم
//            var searcherTypes = searcherType.Split(',').Select(t => t.Trim()).ToList();
//            var jobTypes = jobType.Split(',').Select(t => t.Trim()).ToList();

//            // حساب نسبة التداخل
//            var intersection = searcherTypes.Intersect(jobTypes).Count();
//            var union = searcherTypes.Union(jobTypes).Count();

//            return union == 0 ? 0 : (float)intersection / union;
//        }

//        private float CalculateLocationSimilarity(string searcherLoc, string jobLoc)
//        {
//            if (string.IsNullOrEmpty(searcherLoc)) return 0;
//            if (string.IsNullOrEmpty(jobLoc)) return 0;

//            searcherLoc = NormalizeText(searcherLoc);
//            jobLoc = NormalizeText(jobLoc);

//            // قائمة بالمدن الكبرى ومرادفاتها
//            var majorCities = new Dictionary<string, string[]>
//            {
//                ["صنعاء"] = new[] { "العاصمة", "أمانة العاصمة" },
//                ["الرياض"] = new[] { "منطقة الرياض" }
//            };

//            // التحقق من التطابق التام
//            if (searcherLoc == jobLoc) return 1.0f;

//            // التحقق من المرادفات
//            foreach (var city in majorCities)
//            {
//                if ((city.Key == searcherLoc || city.Value.Contains(searcherLoc)) &&
//                    (city.Key == jobLoc || city.Value.Contains(jobLoc)))
//                {
//                    return 0.9f;
//                }
//            }

//            // إذا لم يكن هناك تطابق، حساب تشابه نصي
//            return CalculateTextSimilarity(searcherLoc, jobLoc);
//        }

//        private float CalculateSpecialSimilarity(string searcherSpecial, string jobSpecial)
//        {
//            if (string.IsNullOrEmpty(searcherSpecial)) return 0;
//            if (string.IsNullOrEmpty(jobSpecial)) return 0;

//            // توحيد التخصصات
//            searcherSpecial = NormalizeSpecialization(searcherSpecial);
//            jobSpecial = NormalizeSpecialization(jobSpecial);

//            // حساب تشابه جيب التمام
//            return CalculateTextSimilarity(searcherSpecial, jobSpecial);
//        }

//        private float CalculateTextSimilarity(string text1, string text2)
//        {
//            if (string.IsNullOrWhiteSpace(text1)) return 0;
//            if (string.IsNullOrWhiteSpace(text2)) return 0;

//            text1 = NormalizeText(text1);
//            text2 = NormalizeText(text2);

//            var tokens1 = TokenizeWithStemming(text1);
//            var tokens2 = TokenizeWithStemming(text2);
//            var allTokens = tokens1.Union(tokens2).Distinct().ToList();

//            var vector1 = allTokens.Select(t => tokens1.Count(x => x == t)).ToArray();
//            var vector2 = allTokens.Select(t => tokens2.Count(x => x == t)).ToArray();

//            float dotProduct = 0, mag1 = 0, mag2 = 0;
//            for (int i = 0; i < allTokens.Count; i++)
//            {
//                dotProduct += vector1[i] * vector2[i];
//                mag1 += vector1[i] * vector1[i];
//                mag2 += vector2[i] * vector2[i];
//            }

//            mag1 = MathF.Sqrt(mag1);
//            mag2 = MathF.Sqrt(mag2);

//            return mag1 == 0 || mag2 == 0 ? 0 : dotProduct / (mag1 * mag2);
//        }

//        private float CalculateFinalScore(Dictionary<string, float> similarities)
//        {
//            return _featureWeights.Sum(kv => kv.Value * similarities[kv.Key]);
//        }

//        private string NormalizeText(string text)
//        {
//            if (string.IsNullOrWhiteSpace(text)) return "";
//            text = Regex.Replace(text, @"[\u064B-\u065F]", ""); // إزالة التشكيل
//            text = Regex.Replace(text, @"[،؛._-]", " "); // استبدال الفواصل
//            return text.Trim().ToLower();
//        }

//        private string NormalizeSpecialization(string spec)
//        {
//            if (string.IsNullOrWhiteSpace(spec)) return "";

//            var techKeywords = new[] { "it", "برمجة", "شبكات", "سوفت وير", "ذكاء" };
//            return techKeywords.Any(k => spec.Contains(k, StringComparison.OrdinalIgnoreCase))
//                ? "تكنولوجيا المعلومات"
//                : spec;
//        }

//        private List<string> TokenizeWithStemming(string text)
//        {
//            return Regex.Split(text, @"\W+")
//                .Where(t => t.Length > 2)
//                .Select(t => t.StartsWith("تكنولوج") ? "تكنولوجيا" : t)
//                .ToList();
//        }

//        private void InitializeModel()
//        {
//            try
//            {
//                if (System.IO.File.Exists(ModelPath))
//                {
//                    _model = _mlContext.Model.Load(ModelPath, out _);
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error loading model: {ex.Message}");
//                _model = null;
//            }
//        }
//    }

//    public class JobRecommendationDto
//    {
//        public Job_advertisement Job { get; set; }
//        public double MatchPercentage { get; set; }
//        public Dictionary<string, float> SimilarityDetails { get; set; }
//    }
//}




//private float CalculateTextSimilarity(string text1, string text2)
//{
//    // 1. التحقق من النصوص الفارغة
//    if (string.IsNullOrWhiteSpace(text1) || string.IsNullOrWhiteSpace(text2))
//        return 0;

//    // 2. توحيد صيغة النصوص
//    text1 = NormalizeText(text1);
//    text2 = NormalizeText(text2);

//    // 3. إذا كانت النصوص متطابقة بعد التوحيد
//    if (text1 == text2) return 1.0f;

//    // 4. تقسيم النصوص إلى كلمات
//    var words1 = TokenizeText(text1); // ["مطور", "ويب"]
//    var words2 = TokenizeText(text2); // ["مبرمج", "مواقع"]

//    // 5. التحقق من وجود كلمات
//    if (words1.Count == 0 || words2.Count == 0) return 0;

//    // 6. إنشاء متجهات الكلمات
//    var allWords = words1.Union(words2).Distinct().ToList(); // ["مطور", "ويب", "مبرمج", "مواقع"]
//    var vector1 = allWords.Select(word => words1.Count(w => w == word)).ToArray(); // [1,1,0,0]
//    var vector2 = allWords.Select(word => words2.Count(w => w == word)).ToArray(); // [0,0,1,1]

//    // 7. حساب التشابه باستخدام جيب التمام (Cosine Similarity)
//    float dotProduct = 0, mag1 = 0, mag2 = 0;
//    for (int i = 0; i < allWords.Count; i++)
//    {
//        dotProduct += vector1[i] * vector2[i]; // 0*0 + 1*1 + ... 
//        mag1 += vector1[i] * vector1[i]; // مجموع مربعات المتجه الأول
//        mag2 += vector2[i] * vector2[i]; // مجموع مربعات المتجه الثاني
//    }

//    mag1 = MathF.Sqrt(mag1); // الجذر التربيعي
//    mag2 = MathF.Sqrt(mag2);

//    // 8. تجنب القسمة على صفر وإرجاع النتيجة
//    return mag1 == 0 || mag2 == 0 ? 0 : dotProduct / (mag1 * mag2);
//}