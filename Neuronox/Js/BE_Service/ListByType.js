tinymce.init({
    selector: ".kt-tinymce",
    plugins: "image code link media",
    images_upload_url: '/TinyMCE/UploadImage',
    toolbar: 'undo redo | anchor link image media file  | code',
    content_css: ['/Kit/bootstrap-5.1.3/bootstrap.min.css', '/CSS/layout.css', '/CSS/devicesInside.css', '/CSS/devicesInsideBEFix.css'],
    content_style: '',
    height: "650px",
    // images_upload_url: 'postAcceptor.php',
    //images_upload_base_path: '/some/basepath',
    // images_upload_credentials: true
});

// 修復 tinymce 無法編輯原始碼的bug!!
$(document).on('focusin', function (e) {
    if ($(e.target).closest(".tox").length) {
        e.stopImmediatePropagation();
    }
});


$(document).ready(function () {



    var headBTN = function (event) {

        var _id = $(this).data('id');


        $("#head_modal").find(".modal-title big").html($(this).data("name-text"));


        $.ajax({
            type: 'post',
            url: '/BE_Service/Ajax_GetPageContent_HeadData',
            data: { ID: _id },
            dataType: 'json',
            success: function (returnData) {
                $("#headForm").find("input[name='PageContentID']").val(returnData.PageContentID);
                $("#headForm").find("input[name='Title']").val(returnData.Title);
                $("#headForm").find("textarea[name='HTML_Summary']").val(returnData.HTML_Summary);
                $("#headForm").find("input[name='Title_en']").val(returnData.Title_en);
                $("#headForm").find("textarea[name='HTML_Summary_en']").val(returnData.HTML_Summary_en);
                $("#headForm").find("textarea[name='HeadMeta']").val(returnData.HeadMeta);
                $("#headForm").find("textarea[name='HeadEndCSS']").val(returnData.HeadEndCSS);
                $("#headForm").find("textarea[name='HeadEndJS']").val(returnData.HeadEndJS);
                $("#headForm").find("textarea[name='BodyEndJS']").val(returnData.BodyEndJS);
            },
            error: function (xhr, error) {
                swal.fire("Something happened", "請聯絡資訊單位", "error");
            }
        });
    };
    $(".headBtn").on("click", headBTN);
    $("#headForm").on("submit", function (event) {
        event.preventDefault();

        $.ajax({
            type: "POST",
            data: $(this).serialize(),
            url: "/BE_Service/Ajax_UpdatePageContent_HeadData",
            success: function (data) {
                console.log(data);
                if (data.IsSuccess) {
                    $("#head_modal").modal('toggle');
                    //location.reload();
                } else {
                    swal.fire("Something happened", data.ErrorMsg, "error");
                }
            },
            error: function (xhr, error) {
                swal.fire("Something happened", "", "error");
            }
        });
    });




    var g_activeID = null;
    var editorsBTN = function (event) {


        $("#editors_modal").find(".modal-title big").html($(this).data("name-text"));


        g_activeID = $(this).data('id');
        $.ajax({
            type: 'post',
            url: '/BE_Service/Ajax_GetPageContent_HTMLData',
            data: { ID: g_activeID },
            dataType: 'json',
            success: function (returnData) {

                tinymce.activeEditor.setContent(returnData.HTML);
            },
            error: function (xhr, error) {
                swal.fire("Something happened", "請聯絡資訊單位", "error");
            }


        });

    };
    $(".editorsBtn").on("click", editorsBTN);

    $("#TinymceBtn").on("click", function (event) {

        $.ajax({
            type: "POST",
            data: { MenuID: g_activeID, HTML: tinymce.activeEditor.getContent() },
            url: "/BE_Service/Ajax_UpdatePageContent_Summernote",
            success: function (data) {
                console.log(data);
                if (data.IsSuccess) {
                    $("#editors_modal").modal('toggle');
                    //location.reload();
                } else {
                    swal.fire("Something happened", data.ErrorMsg, "error");
                }
            },
            error: function (xhr, error) {
                swal.fire("Something happened", "", "error");
            }
        });
    });




    var delBTN_Customize = function (event) {
        Swal.fire({
            title: "要删除此項目嗎...?",
            html: "<strong>" + $(this).data("name-text") + "</strong>",
            showCancelButton: true,
            confirmButtonColor: '#f43972',
            confirmButtonText: '是，我要刪除!',
            cancelButtonText: '取消',
            cancelButtonColor: '#1dc9b7'
        }).then((result) => {
            if (result.value) {
                //刪除資料
                var _id = $(this).data('id');
                $.ajax({
                    type: 'post',
                    url: '/BE_Service/Ajax_CustomizeDel',
                    data: { ID: _id },
                    dataType: 'json',
                    success: function (data) {
                        location.reload();
                    },
                    error: function (xhr, error) {
                        swal.fire("Something happened", "請聯絡開發人員...!", "error");
                    }
                });

            }
        });
    };
    $(".delBTN-customize").on("click", delBTN_Customize);




    var editBlogBtn = function (event) {

        $("#menu_modal").find(".modal-title .EditMode").show();
        $("#menu_modal").find(".modal-title .InsertMode").hide();
        $("#menu_modal").find(".modal-title big").html($(this).data("name-text"));


        $("#menuBlogForm").find("#InsertOrEdit").val("Edit");

        var _id = $(this).data('id');
        $.ajax({
            type: 'post',
            url: '/BE_Blog/Ajax_GetSettingData',
            data: { ID: _id },
            dataType: 'json',
            success: function (returnData) {

                $("#menuBlogForm")[0].reset();

                $("#menuBlogForm").find("#Title").val(returnData.pageContent.Title);

                var d1 = new Date(returnData.pageContent.CreateDT);
                $("#menuBlogForm").find("#CreateDT").val(moment(d1).format("YYYY/MM/DD"));

                if (returnData.pageContent.PostDT !== null) {
                    var d2 = new Date(returnData.pageContent.PostDT);
                    $("#menuBlogForm").find("#PostDT").val(moment(d2).format("YYYY/MM/DD"));
                } else {
                    $("#menuBlogForm").find("#PostDT").val("");
                }

                $("#menuBlogForm").find("#Hits").val(returnData.pageContent.Hits === null ? 0 : returnData.pageContent.Hits);

                $("#menuBlogForm").find("#MenuID").val(returnData.menu.MenuID);
                $("#menuBlogForm").find("#PMenuID").val(returnData.menu.PMenuID);
                $("#menuBlogForm").find("#GroupName").val(returnData.menu.GroupName);
                $("#menuBlogForm").find("#LayerLevel").val(returnData.menu.LayerLevel);
                $("#menuBlogForm").find("#Name_Text").val(returnData.menu.Name_Text);
                $("#menuBlogForm").find("#Name_Text_en").val(returnData.menu.Name_Text_en);
                $("#menuBlogForm").find("#Name_HTML").val(returnData.menu.Name_HTML);
                $("#menuBlogForm").find("#LayerLevel").val(returnData.menu.LayerLevel);
                $("#menuBlogForm").find("#A_Tag_Href").val(returnData.menu.A_Tag_Href);
                $("#menuBlogForm").find("#A_Tag_Target").val(returnData.menu.A_Tag_Target);
                $("#menuBlogForm").find("#IconClass").val(returnData.menu.IconClass);

                $("#menuBlogForm").find("input[name=IsActive][value=" + returnData.menu.IsActive + "]").prop('checked', true);
                $("#menuBlogForm").find("input[name=IsActive_en][value=" + returnData.menu.IsActive_en + "]").prop('checked', true);

            },
            error: function (xhr, error) {
                swal.fire("Something happened", "請聯絡資訊單位(數位發展部)", "error");
            }
        });
    };
    $(".editBlogBtn").on("click", editBlogBtn);

    $("#menuBlogForm").on("submit", function (event) {
        event.preventDefault();

        if ($('input[name*=IsActive_en]:checked').val() === "1") {
            if ($.trim($("#Name_Text_en").val()) === "") {
                swal.fire("請輸入英文版之「選單文字」!!", "", "error");
                return;
            }
        };



        if ($("#menuBlogForm").find("#InsertOrEdit").val() === "") {
            alert("無法判定是否為「新增」或「刪除」！");
            return;
        }

        $.ajax({
            type: "POST",
            data: $(this).serialize(),
            url: "/BE_Blog/Ajax_" + $("#menuBlogForm").find("#InsertOrEdit").val(),
            success: function (data) {
                console.log(data);
                if (data.IsSuccess) {
                    $("#menu_modal").modal('toggle');
                    location.reload();
                } else {
                    swal.fire("Something happened", data.ErrorMsg, "error");
                }
            },
            error: function (xhr, error) {
                swal.fire("Something happened", "", "error");
            }
        });
    });




    var addBlogChildBTN = function (event) {
        $("#menu_modal").find(".modal-title .EditMode").hide();
        $("#menu_modal").find(".modal-title .InsertMode").show();
        $("#menu_modal").find(".modal-title big").html($(this).data("name-text"));

        $("#menuBlogForm")[0].reset();


        $("#menuBlogForm").find("#InsertOrEdit").val("Create");

        $("#menuBlogForm").find("#PMenuID").val($(this).data("p-menu-id"));
        $("#menuBlogForm").find("#GroupName").val($(this).data("group-name"));
        $("#menuBlogForm").find("#LayerLevel").val($(this).data("layer-level"));
    };


    $(".addBlogChildBTN").on("click", addBlogChildBTN);
});