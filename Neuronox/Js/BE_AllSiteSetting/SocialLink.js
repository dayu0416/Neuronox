$(document).ready(function () {


    $("#eForm").on("submit", function (event) {


        event.preventDefault();


        $.ajax({
            type: "POST",
            data: $(this).serialize(),
            url:"/BE_AllSiteSetting/Ajax_SocialLink",
            success: function (data) {

                if (data.IsSuccess) {

                    swal.fire("設置完成!", null, "success");
                } else {
                    swal.fire("Something happened", data.ErrorMsg, "error");
                }
            },
            error: function (xhr, error) {
                swal.fire("Something happened", "", "error");
            }
        });
    });

});