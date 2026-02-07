//附加訊息內容 function
function format(d) {
    var DContent = d.Content;
    if (d.Content != null) { DContent = DContent.replace(/\r\n/g, "<br />") }
    var DResponseRecord = d.ResponseRecord;
    if (d.ResponseRecord != null) { DResponseRecord = DResponseRecord.replace(/\r\n/g, "<br />") }
    var DResponseDT = d.ResponseDT;
    if (d.ResponseDT != null) { DResponseDT = d.ResponseDT.replace("T", " ") }
    return '<div class="rowDetails">' +
                '<div class="group">' +
                    '<table width="100%" border="0" cellpadding="5" cellspacing="0">' +
                        '<tr>' +
                            '<td title="電話"><i class="la la-phone"></i> ' + d.Tel + '</td>' +
                            '<td title="Email"><i class="la la-envelope"></i> ' + d.Email + '</td>' +
                            '<td title="Line"><i class="fab fa-line"></i> ' + d.Line + '</td>' +
                            '<td title="微信"><i class="fab fa-weixin"></i> ' + d.Wechat + '</td>' +
                            '<td title="WhatsApp"><i class="fab fa-whatsapp"></i> ' + d.WhatsApp + '</td>' +
                        '</tr>' +
                    '</table>' +
                '</div>' +
                '<div class="group m--margin-top-10">' +
                    '<div class="kt-font-info">地址:</div>' +
                    '<div class="rowBrandStory">' + d.County + d.Address  + '</div>' +
                '</div>' +
                '<div class="group m--margin-top-10">' +
                    '<div class="kt-font-info">諮詢內容:</div>' +
                    '<div class="rowBrandStory">' + DContent + '</div>' +
                '</div>' +
                '<div class="group m--margin-top-10">' +
                    '<div class="kt-font-info">回覆內容:</div>' +
                    '<div class="rowBrandStory">' + DResponseRecord + '</div>' +
                '</div>' +
                '<div class="group m--margin-top-10">' +
                    '<div class="kt-font-info">回覆人/日期:</div>' +
                    '<div class="rowBrandStory">' + d.ResponseName+" / "+DResponseDT + '</div>' +
                '</div>' +
            '</div>';
}

$(document).ready(function () {
    let table =
        $("#DT_Advisory").DataTable({
            "ajax": {
                "url": "/BE_Advisory/DT_AdvisoryList",
                "type": "POST",
            },
            columns: [
                //{
                //    //這裡的data變數值為sysid，相等於obj.sysid
                //    "data": "sysid", orderable: false, render: function (data, type, obj, meta)
                //    {
                //        return   '<input type="checkbox" value="' + data + '">';
                //    }
                //},
                {//附加訊息按鈕
                    "class": 'details-control ',
                    "orderable": false,
                    "data": null,
                    "defaultContent": '　'
                },
                {
                    "title": "序",
                    "data": "SN",
                    "searchable": false,
                },
                {
                    "title": "識別ID",
                    "data": "UID",
                    "visible": false,
                },
                {
                    "title": "諮詢主題",
                    "data": "Subject",
                    "width": 120,
                },
                {
                    "title": "性別",
                    "data": "Sex",
                    "visible": false,
                },
                {
                    "title": "公司",
                    "data": "CompanyTitle",
                    "width": 200,
                },
                {
                    "title": "姓名",
                    "data": "Name",
                    "render": function (data, type, full, meta) {
                        var reStr = '';
                        if (full.Sex == 0) { reStr = '<i class="fa fa-venus kt-font-danger kt-hidden"></i>' }
                        else if (full.Sex == 1) { reStr = '<i class="fa fa-mars kt-font-info"></i>' }
                        return '<div>' + full.JobTitle +'</div><span>' + reStr + ' ' + full.Name +'</span>';
                    }
                },
                {
                    "title": "建立時間",
                    "data": "CreateDT",
                    "render": function (data, type, full, meta) {
                        if (full.CreateDT != null && full.CreateDT != "") {
                            var reStr = full.CreateDT.replace('T', ' <i class="la la-clock-o"></i>');
                            return '<span>' + reStr + '</span>';
                        }
                    }
                },
                {
                    "title": "回覆狀態",
                    "data": "ResponseStatus",
                    "visible": false,
                },
                {
                    "title": "回覆狀態",
                    "data": "ResponseStatus",
                    "render": function (data, type, full, meta) {
                        var reStr = '<i class="fa fa-times kt-font-danger"></i>';
                        if (full.ResponseStatus == 1) { reStr = '<i class="fa fa-check kt-font-success"></i>' }
                        return '<span>' + reStr + '</span>';
                    }
                },
                {
                    "title": "回覆時間",
                    "data": "ResponseDT",
                    "visible": false,
                    "searchable": false,
                    //"render": function (data, type, full, meta) {
                    //    if (full.UpdateDT != null && full.UpdateDT != "") {
                    //        var reStr = full.UpdateDT.replace('T', ' <i class="la la-clock-o"></i>');
                    //        return '<span>' + reStr + '</span>';
                    //    }
                    //}
                },
                {
                    "title": "回覆人",
                    "data": "ResponseName",
                    "visible": false,
                    "searchable": false,
                },
                {
                    //這裡的data變數值為sysid，相等於row.sysid
                    data: "UID",//資料行繫結屬性
                    orderable: false, // 禁用排序
                    render: function (data, type, row, meta) {
                        //row指的是資料列物件 data變數相等於row.sysid
                        return '<button type="button" id="EditBtn" class="btn btn-outline-primary btn-sm dd_fn" data-toggle="modal" data-target="#dd_modalEdit" data-id="'+row.UID+'">編輯</button>'
                        //return "<a href='" +"@Url.Action("Edit","Home")"+"?sysid=" + data + "' >Edit</a> "
                        //    + "<input type='button' onclick='DelData(" + data + ")'  value='Delete' />";

                    }
                }
            ],
            "dom":  "<'ddr1 row'<'col-sm-12 col-md-6'B><'col-sm-12 col-md-6'f>>" +
                    "<'ddr2 row'<'col-sm-12'tr>>" +
                    "<'ddr3 row'<'col-sm-12 col-md-5'li><'col-sm-12 col-md-7'p>>",
            pageLength: 10,
            lengthMenu: [[5, 10, 20, 50, -1], [5, 10, 20, 50, "All"]],
            language: {
                "lengthMenu": "_MENU_",
                "loadingRecords": "loading...",
                "zeroRecords": "無相關資料...",
                "info": "_START_ ~ _END_, 共 _TOTAL_ 項",
                "infoEmpty": "No records available",
                "infoFiltered": "(filtered from _MAX_ total records)",
                "search": "子查詢:"
            },
            buttons: {
                dom: {
                    container: {
                        tag: 'div',
                        className: 'dd-btn-group'
                    },
                    //buttonContainer: {
                    //    tag: 'span'
                    //},
                    button: {
                        tag: 'button',
                        className: 'btn btn-sm btn-secondary'
                    },
                    buttonLiner: {
                        tag: null
                    }
                },
                buttons: [
                    {
                        text: '<i class="la la-refresh"></i>刷新',
                        className: 'btn-secondary',
                        action: function (e, dt, node, config) {
                            dt.ajax.reload();
                        }
                    },
                    //{
                    //    text: '<i class="la la-plus"></i>新增',
                    //    className: 'btn-success',
                    //    action: function (e, dt, node, config) {
                    //        //DDSmartFormCreateGenerator("ddTableEyeglassesBranch", 1, 'dd_modal', '/Web_EyeglassesBranch/API_Create', 'DDForm', 'DDForm_body');
                    //    }
                    //}
                ]
            },
            //deferRender:true
            initComplete: function () {
                this.api().columns(7).every(function () {
                    var column = this;
                    var select = $('<select class="form-control kt-input" data-col-index="7"><option value="">回覆：全部</option></select>')
                        .appendTo($('#DT_Advisory_filter'))
                        .on('change', function () {
                            var val = $.fn.dataTable.util.escapeRegex(
                                $(this).val()
                            );
                            console.log(column);
                            column
                                .search(val ? '^' + val + '$' : '', true, false)
                                .draw();

                            //console.log("search:"+column.search(val ? '^' + val + '$' : '', true, false));
                        });
                    column.data().unique().sort().each(function (d, j) {
                        var reStr = "未回覆";
                        if (d == 1) { reStr="已回覆"}
                        select.append('<option value="' + d + '">' + reStr + '</option>')
                    });
                });
            }
        });

    //附加訊息
    $('#DT_Advisory tbody').on('click', 'td.details-control', function () {
        var tr = $(this).closest('tr');
        var row = table.row(tr);
        if (row.child.isShown()) {
            // This row is already open - close it
            row.child.hide();
            tr.removeClass('shown');
        }
        else {
            // Open this row
            //$('#ddTable_E_Brand td .rowDetails .group .rowBrandStory img').each(function () {
            //    var imgSrc = $(this).prop('scr');
            //    console.log(imgSrc);
            //    $(this).prop('src', 'https://www.eyemall.com.tw' + imgSrc);
            //});
            //console.log(row.child(format(row.data())));

            row.child(format(row.data())).show();
            tr.addClass('shown');
        }
    });




    $('#DT_Advisory').on('click', '#EditBtn', function (thisID, thisKey, getThis) {
        var row = table.row($(this).parent('td').parent('tr'));
        var data = row.data();
        //console.log(data);
        var _ResponseDT = data.ResponseDT;
        if (data.ResponseDT != null) { _ResponseDT = data.ResponseDT.replace("T", "　")}

        $('#dd_modalEdit .main input[name=Subject]').val(data.Subject);
        $('#dd_modalEdit .main textarea[name=Content]').val(data.Content);
        $('#dd_modalEdit .main input[name=Name]').val(data.Name);
        $('#dd_modalEdit .main input[name=CreateDT]').val(data.CreateDT.replace("T", "　"));

        $('#dd_modalEdit .main textarea[name=ResponseRecord]').val(data.ResponseRecord);
        $('#dd_modalEdit .main input[name=ResponseName]').val(data.ResponseName);
        $('#dd_modalEdit .main input[name=ResponseDT]').val(_ResponseDT);
        $('#dd_modalEdit .main input[name=UID]').val(data.UID);
        //console.log(thisID);
        //$('#dd_modalEdit #iframe_modalEdit').prop('src', '/BE_Advisory/Edit/' + thisID);
    });


    $("#dd_modalEdit #DDForm").on("submit", function (event) {
        event.preventDefault();
        var UID = $('#dd_modalEdit input[name=UID]').val();
        var ResponseRecord = $('#dd_modalEdit textarea[name=ResponseRecord]').val();
        //var ResponseDT = $('#modalReply input[name=u_email]').val();
        //var ResponseName = $('#modalReply input[name=u_subject]').val();
        //var ResponseStatus = $('#modalReply textarea[name=u_cont]').val();
        //console.log("u_ir=" + u_ir + "&u_q=" + encodeURIComponent(u_q) + "&u_email=" + u_email + "&u_subject=" + encodeURIComponent(u_subject) + "&u_cont=" + encodeURIComponent(u_cont) + "&u_date=" + u_date + "&u_response=" + encodeURIComponent(u_response) + "&u_rman=" + encodeURIComponent(u_rman));

        if (ResponseRecord == "" || ResponseRecord == " ") {
            alert("請輸入回覆內容!!");
            return false;
        }
        else
        {
            //console.log($(this).serialize());
            $.ajax({
                url: $("#dd_modalEdit #DDForm").prop("action"),
                data: $(this).serialize(),
                //data: "UID=" + UID + "&ResponseRecord=" + encodeURIComponent(ResponseRecord),
                type: "Post",
                dataType: 'json',
                error: function (re) {
                    alert("儲存失敗[AJAX]");
                },
                success: function (re) {
                    if (re.IsSuccess == true) {
                        toastrMSG("儲存成功!!");
                        //$('#ddTableEyecenter').dataTable().fnDraw(false);
                        $('#dd_modalEdit').modal('hide');
                        $('#DT_Advisory').DataTable().ajax.reload();
                    } else {
                        alert(re.MSG);
                    }
                }
            });
        }
    });
});



function toastrMSG(MSG) {
    toastr.options = {
        "closeButton": false,
        "debug": false,
        "newestOnTop": false,
        "progressBar": false,
        "positionClass": "toast-top-right",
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
    toastr.success(MSG);
}