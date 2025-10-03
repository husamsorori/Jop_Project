$(document).ready(function () {
    $(document).on("click", ".open-modal", function () {
        var url = $(this).data("url");
        var id = $(this).data("id"); // الحصول على ID من العنصر

        // استرجاع رقم المستخدم من الـ Session عبر API
        $.get("/Order/GetUserId", function (userId) {
            $.get(url, { jobId: id, userId: userId }, function (data) {
                $("#modalBody").html(data);
                $("#modalDialog").modal("show");
            });
        });
    });
});
