
var _PCId = null;

    //圖片上傳區
    //修改產品
$(".dropzone1").dropzone({
    url: "/BE_PagePhoto/UploadFiles",
    addRemoveLinks: true,
    dictRemoveFile: "取消上傳",
    autoProcessQueue: false,
    acceptedFiles: 'image/*,.mp4',
    init: function () {
        this.on('sending', function (file, xhr, formData) {
            formData.append('PageContentID', _PCId);
            formData.append('Type', $('input[name=type]:checked', '#myForm').val());
        });
    }
    ,
    success: function (file, response) {
        console.log(response);
        console.log(file);
        $('#kt_modal_photo_manager').modal('hide');
    }
});

var myDropzone = Dropzone.forElement(".dropzone1");//取得實體




var startPhotoManager = function () {


    $('#kt_modal_photo_manager').modal('show');

    //將內容清空
    $(".dz-preview").remove();
    //將上一次append的產品圖片清空
    $('.Preset_Photo').empty();
    $('.carousel-inner').empty();
    $('.carousel-indicators').empty();

    var item;
    //判斷是否有圖片了 沒有的話顯示暫時尚無圖片
    if ($('.carousel-item').length === 0) {
        $("#carouselExampleIndicators").css("background", "url('/images/BE_PagePhoto/noImage_bg.jpg') no-repeat");
    } else {
        $("#carouselExampleIndicators").css("background", "transparent");
    }

    $.ajax({
        type: "POST",
        data: { PCId: _PCId },
        url: "/BE_PagePhoto/Ajax_GetPhotosByPCID",
        success: function (data) {

            if (data.length === 0) {
                $("#carouselExampleIndicators").css("background", "url('/images/BE_PagePhoto/noImage_bg.jpg') no-repeat");
            }


            var _url = "";
            for (item in data) {

                _url = data[item]['URL'];

                if (data[item]['Type'] == 6) {
                    _url = '/images/BE/39550.png';
                }

                $("#carouselExampleIndicators").css("background", "transparent");
                $('.carousel-inner').append('<div class="carousel-item">' +
                    '<div class="delete" data-UID="' + data[item]['UID'] + '"><i class="la la-trash"></i></div>' +
                    '<div class="link"><a href="' + data[item]['URL'] + '" target="_blank"><i class="la la-link"></i></a></div>' +
                    '<img class=' + '"d-block w-100" style="max-height:220px;object-fit:contain" src="' + _url + '" data-UID="' + data[item]['UID'] + '" data-type="' + data[item]['Type'] + '">' +
                    '<div class="col-12 m-auto pt-4">' +
                    '<select class="form-control photoType" name="type" data-uid="' + data[item]['UID'] + '" style="color:red;font-size:110%">' +
                    _ddOptionsString +
                    '</select><br>' +
                    '<div class="form-group row"><label class="col-2 col-form-label">圖片說明:</label><div class="col-10"><input class="form-control photoDesc" id="photoDesc' + item + '" name="Type" data-uid="' + data[item]['UID'] + '"></div></div>' +
                    '<div class="form-group row d-none "><label class="col-2 col-form-label">語言版本:</label><div class="col-10"><div class="kt-radio-inline">' +
                    '<label class="kt-radio"><input type="radio" class="Lang" name="Lang' + item + '" data-uid="' + data[item]['UID'] + '" value="tw"> 正體中文 <span></span></label>' +
                    '<label class="kt-radio kt-radio--success"><input type="radio" class="Lang" name="Lang' + item + '" data-uid="' + data[item]['UID'] + '" value="en"> 英文<span></span></label>' + '</div></div></div>' +
                    '</div>' +
                    '</div>');

                $('.carousel-indicators').append('<li class="indiItem" id="indiItem' + data[item]['UID'] + '" data-target="#carouselExampleIndicators" data-slide-to="' + item + '"></li>');


                $("#photoDesc" + item).val(data[item]['Description']);

                //console.log(item);
                //console.log(data[item]['Lang']);
                var adjLang = data[item]['Lang'] === null ? "" : data[item]['Lang'];
                //console.log(adjLang);
                $("input[name=Lang" + item + "][value='" + adjLang + "']").prop('checked', true);


            }

            $(".carousel-inner").on('click', '.delete', function (e) {

                var _uid = $(this).data("uid");

                var carousel_inner = $(".carousel-indicators").find("#indiItem" + _uid);

                var carousel_item = $(this).parent('.carousel-item');

                swal.fire({
                    title: '刪除圖片',
                    text: "此動作無法復原，請確認!",
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: '是，確定刪除',
                    cancelButtonText: '取消'
                }).then(function (result) {
                    if (result.value) {

                        $.post("/BE_PagePhoto/Ajax_DeleteByUID", { UID: _uid }, function (data) { }, "json");

                        carousel_inner.remove();
                        carousel_item.remove();
                        $('.indiItem').first().addClass('active');
                        $('.carousel-item').first().addClass('active');
                        if ($('.carousel-item').length === 0) {
                            $("#carouselExampleIndicators").css("background", "url('/images/BE_PagePhoto/noImage_bg.jpg') no-repeat");
                        } else {
                            $("#carouselExampleIndicators").css("background", "transparent");
                        }

                    }
                });

            });



            toastr.options = {
                "closeButton": true,
                "debug": false,
                "newestOnTop": true,
                "progressBar": true,
                "positionClass": "toast-bottom-right",
                "preventDuplicates": false,
                "onclick": null,
                "showDuration": "300",
                "hideDuration": "1000",
                "timeOut": "5000",
                "extendedTimeOut": "1000",
                "showEasing": "swing",
                "hideEasing": "linear",
                "showMethod": "fadeIn",
                "hideMethod": "fadeOut"
            };


            $(".photoType").on('change', function () {
                var _type = $(this).val();
                var _uid = $(this).data("uid");

                $.ajax({
                    type: "POST",
                    data: { Type: _type, UID: _uid },
                    url: "/BE_PagePhoto/Ajax_UpdateTypeByUID",
                    success: function (data) {
                        console.log('Type updated!');
                        toastr.success("「圖片類別」已於更新儲存...!");
                    },
                    error: function (xhr, error) {
                        swal.fire("Something happened", "", "error");
                    }
                });

            });

            $('.photoDesc').on('change', function () {
                var _desc = $(this).val();
                var _uid = $(this).data("uid");

                $.ajax({
                    type: "POST",
                    data: { Desc: _desc, UID: _uid },
                    url: "/BE_PagePhoto/Ajax_UpdateDescByUID",
                    success: function (data) {
                        console.log('Desc updated!');
                        toastr.success("「圖片說明」已於更新儲存...!");
                    },
                    error: function (xhr, error) {
                        swal.fire("Something happened", "", "error");
                    }
                });

            });



            $('.Lang').on('change', function () {
                var _lang = $(this).val();
                var _uid = $(this).data("uid");

                console.log(_lang);
                console.log(_uid);

                $.ajax({
                    type: "POST",
                    data: { Lang: _lang, UID: _uid },
                    url: "/BE_PagePhoto/Ajax_UpdateLangByUID",
                    success: function (data) {
                        console.log('Lang updated!');

                        toastr.success("「語言版本」已於更新儲存...!");

                    },
                    error: function (xhr, error) {
                        swal.fire("Something happened", "", "error");
                    }
                });

            });





            $('.carousel-item').first().addClass('active');//讓第一張圖片是active狀態
            $('.indiItem').first().addClass('active');//讓第一張圖片是active狀態
            $('.w-100').click(); //讓各自圖片取得自己的Type
        },
        error: function (xhr, error) {
            swal.fire("Something happened", "", "error");
        }
    });
};

$(".btn-photo-manager").on('click', function () {


    $("#kt_modal_photo_manager").find(".modal-title big").html($(this).data("name-text"));



    if ($(this).data('pcid')) {
        _PCId = $(this).data("pcid");
    } else {
        if ($(this).data('menu-id')) {
            $.post("/BE_PagePhoto/Ajax_Find_or_Create_PCID_ByMenuID", { MenuID: $(this).data('menu-id') }, function (data) {
                _PCId = data;
                startPhotoManager();
            }, "json");
        } else {
            alert('請先設定 PageContentID 或 MenuID！');
        }
        return;
    }

    if (_PCId === null) {
        swal.fire("Something happened", "PageContentID 或 MenuID 未設定 或 找不到 PageContentID ！", "error");
        return;
    }

    startPhotoManager();


});


$("#myForm").on('submit', function () {

    event.preventDefault();
    if (myDropzone.getQueuedFiles().length > 0) {
        myDropzone.processQueue();
    } else {
        myDropzone.uploadFiles([]); //send empty
    }

});


//讓各自圖片取得自己的Type
$("#carouselExampleIndicators").on('click', '.w-100', function () {
    $('.photoType').each(function () {
        var type = $(this).parents().siblings('.w-100').attr("data-type")
        $(this).val(type)
    })
});
    
    
