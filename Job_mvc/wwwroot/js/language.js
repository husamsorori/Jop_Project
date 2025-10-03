// قاموس الترجمات
const translations = {
    ar: {
        welcome: "مرحباً بك",
        login: "تسجيل الدخول",
        register: "إنشاء حساب",
        language: "اللغة",
        signin: "تسجيل الدخول",
        email: "البريد الإلكتروني",
        password: "كلمة السر",
        login: "دخول"
    },
    en: {
        welcome: "Welcome",
        login: "Login",
        register: "Register",
        language: "Language",
        signin: "Sign In",
        email: "Email",
        password: "Password",
        login: "Login"
    }
};

// الحصول على اللغة المحفوظة أو تعيين العربية كافتراضي
let currentLang = localStorage.getItem('language') || 'ar';
document.documentElement.lang = currentLang;
document.documentElement.dir = currentLang === 'ar' ? 'rtl' : 'ltr';

// تحديث النصوص عند تحميل الصفحة
updateTexts();

function toggleLanguage() {
    // تبديل اللغة
    currentLang = currentLang === 'ar' ? 'en' : 'ar';

    // تحديث اتجاه الصفحة
    document.documentElement.lang = currentLang;
    document.documentElement.dir = currentLang === 'ar' ? 'rtl' : 'ltr';

    // تحديث زر اللغة
    document.getElementById('langCode').textContent = currentLang.toUpperCase();

    // حفظ اللغة في التخزين المحلي
    localStorage.setItem('language', currentLang);

    // تحديث جميع النصوص
    updateTexts();
}

function updateTexts() {
    // تحديث جميع العناصر التي تحتاج إلى ترجمة
    const elements = document.querySelectorAll('[data-translate]');
    elements.forEach(element => {
        const key = element.getAttribute('data-translate');
        element.textContent = translations[currentLang][key];
    });

    // تحديث CSS للتنسيقات المعتمدة على اللغة
    updateStyles();
}

function updateStyles() {
    const buttons = document.querySelectorAll('.auth-btn');
    if (currentLang === 'en') {
        buttons.forEach(btn => {
            btn.style.fontSize = '1.8rem'; // حجم خط أصغر للإنجليزية
        });
        document.querySelector('.language-selector').style.right = 'auto';
        document.querySelector('.language-selector').style.left = '20px';
    } else {
        buttons.forEach(btn => {
            btn.style.fontSize = '2.1rem'; // إعادة الحجم الأصلي للعربية
        });
        document.querySelector('.language-selector').style.left = 'auto';
        document.querySelector('.language-selector').style.right = '20px';
    }
} 