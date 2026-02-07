//附加訊息內容 function
function format(d) {
    var DCreateDT = d.CreateDT;
    if (d.CreateDT != null) { DCreateDT = d.CreateDT.replace("T", " ") }
    var DUpdateDTDT = d.UpdateDT;
    if (d.UpdateDT != null) { DUpdateDTDT = d.UpdateDT.replace("T", " ") }
    return '<div class="rowDetails">' +
                '<div class="group m--margin-top-10">' +
                    '<div class="kt-font-info">建立人/日期:</div>' +
                    '<div class="rowBrandStory">' + d.CreateName+" / "+DCreateDT + '</div>' +
                '</div>' +
                '<div class="group m--margin-top-10">' +
                    '<div class="kt-font-info">更新人/日期:</div>' +
                    '<div class="rowBrandStory">' + d.UpdateName+" / "+DUpdateDTDT + '</div>' +
                '</div>' +
            '</div>';
}

$(document).ready(function () {
    let table =
        $("#DT_Chronology").DataTable({
            "ajax": {
                "url": "/BE_AboutSetting/DT_ChronologyList",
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
                    "searchable": false,
                },
                {
                    "title": "年份",
                    "data": "Year",
                },
                {
                    "title": "內容",
                    "data": "Text",
                    //"width": 300,
                },
                {
                    "title": "內容排序",
                    "data": "TextPriority",
                    "searchable": false,
                },
                {
                    "title": "上線狀態",
                    "data": "IsOnline",
                    "visible": false,
                },
                {
                    "title": "上線狀態",
                    "data": "IsOnline",
                    "render": function (data, type, full, meta) {
                        var reStr = '<i class="fa fa-times kt-font-danger"></i>';
                        if (full.IsOnline == 1) { reStr = '<i class="fa fa-check kt-font-success"></i>' }
                        return '<span>' + reStr + '</span>';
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
                    "title": "建立人",
                    "data": "CreateName",
                    "visible": false,
                    "searchable": false,
                },
                {
                    "title": "更新時間",
                    "data": "UpdateDT",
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
                    "title": "更新人",
                    "data": "UpdateName",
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
                    {
                        text: '<i class="la la-plus"></i>新增',
                        className: 'btn-success',
                        action: function (e, dt, node, config) {
                            //DDSmartFormCreateGenerator("ddTableEyeglassesBranch", 1, 'dd_modal', '/Web_EyeglassesBranch/API_Create', 'DDForm', 'DDForm_body');
                            $('#dd_modalCreate').modal().show();
                        }
                    }
                ]
            },
            //deferRender:true
            initComplete: function () {
                this.api().columns(6).every(function () {
                    var column = this;
                    var select = $('<select class="form-control kt-input" data-col-index="7"><option value="">上線狀態：全部</option></select>')
                        .appendTo($('#DT_Chronology_filter'))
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
                        var reStr = "下線";
                        if (d == 1) { reStr="上線"}
                        select.append('<option value="' + d + '">' + reStr + '</option>')
                    });
                });
            }
        });

    //附加訊息
    $('#DT_Chronology tbody').on('click', 'td.details-control', function () {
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


    //只能輸入數字
    $('.modal .main input[name=Year],.modal .main input[name=TextPriority]').keyup(function () {
        if (isNaN($(this).val())) {
            this.value = this.value.replace(/\D/, '');
        }
    });
    //新增
    $("#dd_modalCreate #DDForm").on("submit", function (event) {
        event.preventDefault();

        $.ajax({
            url: $("#dd_modalCreate #DDForm").prop("action"),
            data: $(this).serialize(),            
            type: "Post",
            dataType: 'json',
            error: function (re) {
                alert("儲存失敗[AJAX]");
            },
            success: function (re) {
                if (re.IsSuccess == true) {
                    toastrMSG("儲存成功!!");
                    //$('#ddTableEyecenter').dataTable().fnDraw(false);
                    $('#dd_modalCreate').modal('hide');
                    $('#DT_Chronology').DataTable().ajax.reload();
                } else {
                    alert(re.MSG);
                }
            }
        });
    });
    //編輯
    $('#DT_Chronology').on('click', '#EditBtn', function (thisID, thisKey, getThis) {
        var row = table.row($(this).parent('td').parent('tr'));
        var data = row.data();
        //console.log(data);
        //var _ResponseDT = data.ResponseDT;
        //if (data.ResponseDT != null) { _ResponseDT = data.ResponseDT.replace("T", "　")}

        $('#dd_modalEdit .main input[name=UID]').val(data.UID);
        $('#dd_modalEdit .main input[name=Year]').val(data.Year);
        $('#dd_modalEdit .main input[name=Text]').val(data.Text);
        $('#dd_modalEdit .main input[name=TextPriority]').val(data.TextPriority);
        $('#dd_modalEdit .main select[name=IsOnline]').val(data.IsOnline);
        if (data.IsOnline == 1) {
            $('#dd_modalEdit .main select[name=IsOnline] option[value=1]').prop('Selected', true);
        } else {
            $('#dd_modalEdit .main select[name=IsOnline] option[value=0]').prop('Selected', true);
        }
    });
    $("#dd_modalEdit #DDForm").on("submit", function (event) {
        event.preventDefault();
        //var UID = $('#dd_modalEdit input[name=UID]').val();
        //var ResponseRecord = $('#dd_modalEdit textarea[name=ResponseRecord]').val();
        //var ResponseDT = $('#modalReply input[name=u_email]').val();
        //var ResponseName = $('#modalReply input[name=u_subject]').val();
        //var ResponseStatus = $('#modalReply textarea[name=u_cont]').val();
        //console.log("u_ir=" + u_ir + "&u_q=" + encodeURIComponent(u_q) + "&u_email=" + u_email + "&u_subject=" + encodeURIComponent(u_subject) + "&u_cont=" + encodeURIComponent(u_cont) + "&u_date=" + u_date + "&u_response=" + encodeURIComponent(u_response) + "&u_rman=" + encodeURIComponent(u_rman));
        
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
                    $('#DT_Chronology').DataTable().ajax.reload();
                } else {
                    alert(re.MSG);
                }
            }
        });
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