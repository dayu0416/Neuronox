"use strict";
var KTTinymce = {
    init: function () {

        tinymce.init({
            selector: ".kt-tinymce",
            plugins: "image code link media",
            images_upload_url: '/TinyMCE/UploadImage',
            toolbar: 'undo redo | anchor link image media file  | code',
            content_css: _myContent_css,
            content_style: '',
            height: "650px",
            //file_picker_types: 'file image media',
            //file_picker_callback: function (cb, value, meta) {
            //    var input = document.createElement('input');
            //    input.setAttribute('type', 'file');
            //    input.setAttribute('accept', 'image/*');

            ///*
            //    Note: In modern browsers input[type="file"] is functional without
            //    even adding it to the DOM, but that might not be the case in some older
            //    or quirky browsers like IE, so you might want to add it to the DOM
            //    just in case, and visually hide it. And do not forget do remove it
            //    once you do not need it anymore.
            //*/
            //// 官方文件 https://www.tiny.cloud/docs/configure/file-image-upload/#file_picker_callback
            //input.onchange = function () {
            //    var file = this.files[0];

            //    var reader = new FileReader();
            //    reader.onload = function () {
            //        /*
            //            Note: Now we need to register the blob in TinyMCEs image blob
            //            registry. In the next release this part hopefully won't be
            //            necessary, as we are looking to handle it internally.
            //        */
            //        var id = 'blobid' + (new Date()).getTime();
            //        var blobCache = tinymce.activeEditor.editorUpload.blobCache;
            //        var base64 = reader.result.split(',')[1];
            //        var blobInfo = blobCache.create(id, file, base64);
            //        blobCache.add(blobInfo);

            //        /* call the callback and populate the Title field with the file name */
            //        cb(blobInfo.blobUri(), { title: file.name });
            //    };
            //    reader.readAsDataURL(file);
            //};

            //input.click();
            //},
            //// images_upload_url: 'postAcceptor.php',
            ////images_upload_base_path: '/some/basepath',
            //// images_upload_credentials: true
        });

    }

};
jQuery(document).ready(function () {
    KTTinymce.init();


    $("#eForm").on("submit", function (event) {
        event.preventDefault();


        $.ajax({
            type: "POST",
            data: $(this).serialize(),
            url: "/BE_AllSiteSetting/Ajax_PartialHTML",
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