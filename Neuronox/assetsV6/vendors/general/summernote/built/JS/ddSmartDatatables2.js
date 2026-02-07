'use strict';
var ddDatatablesDataSourceAjaxClient = function () {
    var a = 1;
    var ddObj = {};
    var ddFormRenderConfig = {};
    var prepareRender = {
        FullName: function (data, type, full, meta) {
            if (full.eMemberID) {
                return '<a href="/CRM_Customers/Detail?eMemberID=' + full.eMemberID + '" target="_blank">' + data + '</a>';
            }
            else {
                return data;
            }
        },
        IsClosed: function (data, type, full, meta) {
            var status = {
                0: { 'title': '服务中', 'class': 'kt-font-info' },
                1: { 'title': '已闭点', 'class': 'kt-font-warning' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="' + status[data]["class"] + '">' + status[data].title + '</span>';
        },
        Gender: function (data, type, full, meta) {
            var status = {
                1: { 'title': '男', 'class': 'kt-badge--info' },
                2: { 'title': '女', 'class': 'kt-badge--danger' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="kt-badge ' + status[data]["class"] + ' kt-badge--md kt-badge--rounded">' + status[data].title + '</span>';
        },
        IsUnusing: function (data, type, full, meta) {
            var status = {
                0: { 'title': '使用中', 'class': 'kt-font-info' },
                1: { 'title': '已停用', 'class': 'kt-font-warning' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="' + status[data]["class"] + '">' + status[data].title + '</span>';
        },
        ServiceTypeID: function (data, type, full, meta) {
            var status = {
                1: { 'title': 'LASIK', 'class': 'kt-font-primary' },
                2: { 'title': 'OK', 'class': 'kt-font-info' },
                3: { 'title': 'CATA', 'class': 'kt-font-info' },
                4: { 'title': 'ICL', 'class': 'kt-font-info' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="' + status[data]["class"] + '">' + status[data].title + '</span>';
        },
        IsExpired: function (data, type, full, meta) {
            var status = {
                0: { 'title': '无', 'class': 'kt-label-font-color-1' },
                1: { 'title': '已到期', 'class': 'kt-font-danger' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="' + status[data]["class"] + '">' + status[data].title + '</span>';
        },
        IsUsed: function (data, type, full, meta) {
            var status = {
                0: { 'title': '未使用', 'class': 'kt-label-font-color-1' },
                1: { 'title': '已使用', 'class': 'kt-font-danger' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="' + status[data]["class"] + '">' + status[data].title + '</span>';
        },
        IsMember: function (data, type, full, meta) {
            var status = {
                0: { 'title': '非会员,可邀入会', 'class': 'kt-font-success' },
                1: { 'title': '已是会员', 'class': 'kt-label-font-color-1' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="' + status[data]["class"] + '">' + status[data].title + '</span>';
        },
        IsCancel_ExchangePoint4Gift: function (data, type, full, meta) {
            var status = {
                0: { 'title': '兑换中', 'class': 'kt-font-success' },
                1: { 'title': '取消兑换', 'class': 'kt-font-danger' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="' + status[data]["class"] + '">' + status[data].title + '</span>';
        },
        Status_ExchangePoint4Gift: function (data, type, full, meta) {
            var status = {
                0: { 'title': '处理中', 'class': 'kt-font-dark' },
                1: { 'title': '兑换完成', 'class': 'kt-font-info' },
                99: { 'title': '已取消', 'class': 'kt-font-warning' },
                999: { 'title': '已还原', 'class': 'kt-font-danger' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="' + status[data]["class"] + '">' + status[data].title + '</span>';
        },
        IsForSystem: function (data, type, full, meta) {
            var status = {
                0: { 'title': '系统用', 'class': 'kt-font-danger' },
                1: { 'title': '系统用', 'class': 'kt-font-danger' },
                2: { 'title': '自定义', 'class': 'kt-font-info' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="' + status[data]["class"] + '">' + status[data].title + '</span>';
        },
        IsUsingCoupon: function (data, type, full, meta) {
            var status = {
                0: { 'class': '' },
                1: { 'class': 'fa fa-check kt-font-success' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<i class="' + status[data]["class"] + '"></i>';
        },
        SugeryBookingPrice_Mixed: function (data, type, full, meta) {
            var _SugeryBookingPrice_Org = full.SugeryBookingPrice_Org === null ? "/" : full.SugeryBookingPrice_Org;
            var _SugeryBookingPrice = full.SugeryBookingPrice === null ? "/" : full.SugeryBookingPrice;
            var _SugeryBookingPrice_Deposit = full.SugeryBookingPrice_Deposit === null ? "/" : full.SugeryBookingPrice_Deposit;
            return '<span>' + _SugeryBookingPrice_Org + '_' + _SugeryBookingPrice + '_' + _SugeryBookingPrice_Deposit + '</span>';
        }
    };
    var actionColumnDefs_Render = {
        _Default: function (data, type, full, meta) {
            var _thisRowDataShortInfo = "<span>" + Object.values(full)[1] + "</span>";
            for (var i = 2; i <= 4; i++) {
                if (Object.values(full)[i] !== undefined)
                    _thisRowDataShortInfo += "<span>" + Object.values(full)[i] + "</span>";
            }
            return "\n                        <span class=\"dropdown\">\n                            <a href=\"#\" class=\"btn btn-sm btn-clean btn-icon btn-icon-md\" data-toggle=\"dropdown\" aria-expanded=\"true\">\n                              <i class=\"la la-ellipsis-h\"></i>\n                            </a>\n                            <div class=\"dropdown-menu dropdown-menu-right\">\n                                <a href=\"#\" class=\"dropdown-item dd_default_edit_fn\" data-row=\"" + meta.row + "\" data-id=\"" + full.ID + "\" data-this-row-info=\"" + _thisRowDataShortInfo + "\"><i class=\"la la-edit\"></i> \u4FEE\u6539</span>\n                                <a href=\"#\" class=\"dropdown-item dd_default_del_fn\" data-id=\"" + full.ID + "\"  data-this-row-info=\"" + _thisRowDataShortInfo + "\"><i class=\"la la-trash\"></i> \u5220\u9664</a>\n                            </div>\n                        </span>\n                        ";
        }
    };
    var formGroupHtml_Render = {
        Key: function (_el) {
            return "\n                    <input type=\"hidden\" name=\"" + _el.data + "\">\n                    ";
        },
        Text: function (_el, _CRUD) {
            var _h5pattern = '';
            if (!_el.FormNullable && _el.FormNullable !== null) {
                _h5pattern = "required";
            }
            var _att_disabled = false, _att_readonly = false;
            if (_CRUD === 'Create') {
                if (_el.FormCreateDisabled === true)
                    _att_disabled = true;
                if (_el.FormCreateReadonly === true)
                    _att_readonly = true;
            }
            else if (_CRUD === 'Update') {
                if (_el.FormUpdateDisabled === true)
                    _att_disabled = true;
                if (_el.FormUpdateReadonly === true)
                    _att_readonly = true;
            }
            return "\n                    <div class=\"form-group\">\n                        <label for=\"" + _el.data + "\" class=\"form-control-label\">" + _el.title + ":</label>\n                        <input type=\"text\" name=\"" + _el.data + "\" id=\"" + _el.data + "\" class=\"form-control " + _el.FormClassName + "\" maxlength=\""
                + _el.FormMaxLength + "\" "
                + _h5pattern + " "
                + _el.FormAttributes + " "
                + (_att_disabled === true ? 'disabled="disabled"' : '') + " "
                + (_att_readonly === true ? 'readonly' : '') + " "
                + "><span class=\"form-text text-muted\">" + (_att_disabled === true || _att_readonly === true ? '*不开放编辑' : '') + "</span>\n                    </div>\n                    ";
        },
        Password: function (_el) {
            return "\n                        <script>\n                            var pwdVal1 = \"\", pwdVal2 = \"\";\n                        </script>\n                        <div class=\"form-group\">\n                            <label class=\"form-control-label\" for=\"iptPwd1\">\u5BC6\u7801:</label>\n                            <input type=\"password\" class=\"form-control --is-valid --is-invalid\" id=\"iptPwd1\" name=\"" + _el.data + "\"\n                                   required pattern=\"(?=.*\\d)(?=.*[A-Za-z]).{6,}\"\n                                   title=\"\u5BC6\u7801\u5FC5\u97006\u4E2A\u5B57\u4EE5\u4E0A\u3001\u81F3\u5C11\u67091\u4E2A\u6570\u5B57\u3001\u4E0E1\u4E2A\u82F1\u6587\u5B57(\u5927\u5C0F\u5B57\u4E0D\u62D8)\"\n                                   onchange=\"pwdVal1 = this.value; if (pwdVal2 === '') return; if (pwdVal1 !== pwdVal2) { $('#pwdChk').show() } else { $('#pwdChk').hide(); }\">\n                            <div class=\"valid-feedback\"></div>\n                            <div class=\"invalid-feedback\"></div>\n                            <span class=\"form-text text-muted\">\u8BF7\u8F93\u51656\u4E2A\u4EE5\u4E0A\u7684\u5B57\u5143\uFF08\u542B\u82F1\u6587\u4E0E\u6570\u5B57\uFF09</span>\n                        </div>\n                        <div class=\"form-group\">\n                            <label class=\"form-control-label\" for=\"iptPwd2\">\u518D\u786E\u8BA4\u5BC6\u7801:</label>\n                            <input type=\"password\" class=\"form-control --is-valid --is-invalid\" id=\"iptPwd2\"\n                                   required\n                                   onchange=\"pwdVal2 = this.value; if (pwdVal1 !== pwdVal2) { $('#pwdChk').show();this.setCustomValidity('\u60A8\u8F38\u5165\u7684\u5169\u6B21\u5BC6\u78BC\u4E0D\u540C\uFF01'); } else { $('#pwdChk').hide();this.setCustomValidity(''); }\">\n                            <div id=\"pwdChk\" class=\"form-text text-danger\" style=\"display:none\">\u518D\u786E\u8BA4\u5BC6\u7801\u4E0D\u4E00\u81F4\uFF0C\u8BF7\u91CD\u65B0\u8F93\u5165!!</div>\n                        </div>\n                    ";
        },
        textarea: function (_el) {
            return "\n                    <div class=\"form-group\">\n                        <label for=\"" + _el.data + "\" class=\"form-control-label\">" + _el.title + ":</label>\n                        <textarea name=\"" + _el.data + "\" id=\"" + _el.data + "\" class=\"form-control " + _el.FormClassName + "\"></textarea>\n                    </div>\n                    ";
        },
        Int: function (_el) {
            var _returnHTML = '';
            var _radioOptionHtmlRender = {
                IsClosed: function () {
                    var _i = {
                        0: { 'title': '服务中', 'class': 'kt-font-info' },
                        1: { 'title': '已闭点', 'class': 'kt-font-warning' }
                    };
                    var _str = '';
                    $.each(_i, function (idx, v) {
                        _str += "<label class=\"kt-radio " + v["class"] + "\"><input type=\"radio\" value=\"" + idx + "\" name=\"" + _el.data + "\"> " + v.title + "<span></span></label>";
                    });
                    return _str;
                },
                Gender: function () {
                    var _i = {
                        1: { 'title': '男', 'class': 'kt-radio--info' },
                        2: { 'title': '女', 'class': 'kt-radio--danger' }
                    };
                    var _str = '';
                    $.each(_i, function (idx, value) {
                        _str += "<label class=\"kt-radio " + v["class"] + "\"><input type=\"radio\" value=\"" + idx + "\" name=\"" + _el.data + "\"> " + v.title + "<span></span></label>";
                    });
                    return _str;
                },
                IsUnusing: function () {
                    var _i = {
                        0: { 'title': '使用中', 'class': 'kt-font-info' },
                        1: { 'title': '已停用', 'class': 'kt-font-warning' }
                    };
                    var _str = '';
                    $.each(_i, function (idx, v) {
                        _str += "<label class=\"kt-radio " + v["class"] + "\"><input type=\"radio\" value=\"" + idx + "\" name=\"" + _el.data + "\"> " + v.title + "<span></span></label>";
                    });
                    return _str;
                },
                ServiceTypeID: function () {
                    var _i = {
                        1: { 'title': 'LASIK', 'class': 'kt-font-primary' },
                        2: { 'title': 'OK', 'class': 'kt-font-info' },
                        3: { 'title': 'CATA', 'class': 'kt-font-info' },
                        4: { 'title': 'ICL', 'class': 'kt-font-info' }
                    };
                    var _str = '';
                    $.each(_i, function (idx, v) {
                        _str += "<label class=\"kt-radio " + v["class"] + "\"><input type=\"radio\" value=\"" + idx + "\" name=\"" + _el.data + "\"> " + v.title + "<span></span></label>";
                    });
                    return _str;
                }
            };
            if (_radioOptionHtmlRender.hasOwnProperty(_el.data)) {
                _returnHTML = "<div class=\"form-group\"><label>" + _el.title + "</label><div class=\"kt-radio-inline\">";
                _returnHTML += _radioOptionHtmlRender[_el.data]();
                _returnHTML += "</div><span class=\"form-text text-muted\"></span></div>";
            }
            return _returnHTML;
        }
    };
    //https://datatables.net/reference/option/dom
    var prepareDOMString = "<'ddr1 row'<'col-sm-12 col-md-6'B><'col-sm-12 col-md-6'f>>" +
        "<'ddr2 row'<'col-sm-12'tr>>" +
        "<'ddr3 row'<'col-sm-12 col-md-5'li><'col-sm-12 col-md-7'p>>";
    //var prepareDOMString = "<'row'<'col-sm-6 text-left'f><'col-sm-6 text-right'B>><'row'<'col-sm-12'tr>><'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7 dataTables_pager'lp>>";
    var prepareButton_Render = [
        //'copy', 'excelHtml5', 'print', //Built-in buttons
        {
            extend: 'myAddBtn',
            text: '<i class="la la-plus"></i>新增',
            className: 'btn-secondary'
        },
        {
            text: '<i class="la la-refresh"></i>刷新',
            className: 'btn-secondary',
            action: function (e, dt, node, config) {
                dt.ajax.reload();
            }
        }
    ];
    var initTable = function (_tag_dd_datatables) {
        var _controlerName = _tag_dd_datatables.data("controllers");
        var _actionName = _tag_dd_datatables.data("action");
        var _pageLength = _tag_dd_datatables.data("page-length");
        var _defaultAddBtnHidden = _tag_dd_datatables.data("default-add-btn-hidden");
        var _getDataTablesConfig = '/FrontEndDataTables/Config';
        var _getDataURL = '/' + _controlerName + '/' + _actionName;
        $.ajax({
            type: "POST",
            url: _getDataTablesConfig,
            data: { controlerName: _controlerName, actionName: _actionName },
            success: function (Response) {
                //DOM 準備
                if (Response.dataTableConfig.DOM === null) {
                    Response.dataTableConfig.DOM = prepareDOMString;
                }
                //按鈕
                if (typeof _defaultAddBtnHidden !== 'undefined') {
                    if (_defaultAddBtnHidden === "hidden") {
                        for (var i = 0; i < prepareButton_Render.length; i++) {
                            if (prepareButton_Render[i].extend === 'myAddBtn') {
                                prepareButton_Render.splice(i, 1);
                            }
                        }
                    }
                }
                //最後一欄：ACTION 欄位的設定（此欄位為本模組必要項目）
                var _actionBTN_ColumnDefs = Object;
                var _key = _controlerName + '_' + _actionName;
                if (_key in G_actionColumnDefs_Render) {
                    _actionBTN_ColumnDefs = G_actionColumnDefs_Render[_key];
                }
                else {
                    _actionBTN_ColumnDefs = actionColumnDefs_Render['_Default'];
                }
                //從 _response.dataTableConfig.DataTablesColumns 的陣列中的每一個物件中
                //取出 data 值，如 data:"IsClosed"
                //看看該值是否有在上方的 prepareRender 的物件中有定義
                //若有，則將 render 的值加到該陣列的物件中
                //var _cloumns = [
                //    { data: "SN", title: "SN", width: "30px", orderable: false, className: "dt-center", responsivePriority: 0,render:[----本段程式在控制此-----]  },
                //    { data: "ClinicName", title: "Text", width: "50%", className: "", orderable: true, responsivePriority: 0,render:[----本段程式在控制此-----]   },
                //    { data: "IsClosed", title: "Status", width: "", className: "dt-center", orderable: true, responsivePriority: -1,render:[----本段程式在控制此-----]  },
                //    { data: "Action", title: "", width: "", className: "dt-center", responsivePriority: -1,render:[----本段程式在控制此-----]  },
                //];
                ddFormRenderConfig[_key] = Response.ddFormRenderConfig;
                Response.dataTableConfig.DataTablesColumns.forEach(function (el) {
                    if (el.data in prepareRender) {
                        el.render = prepareRender[el.data];
                    }
                });
                // 元件内的 扩充按钮的过程 https://datatables.net/extensions/buttons/custom
                $.fn.dataTable.ext.buttons.myAddBtn = {
                    action: function (e, dt, node, config) {
                        $("#dd_modal_title").html("新增");
                        $("#dd_modal_body_title").html("");
                        //動態表单reset
                        $("#dd_modal_body_form_body").empty();
                        $("#dd_modal_content_form").off('submit'); //remove event
                        $("#dd_modal_content_form").attr("action", "/" + ddFormRenderConfig[_key].controlerName + "/Ajax_Create");
                        ddFormRenderConfig[_key].formColumns.forEach(function (el) {
                            if (formGroupHtml_Render.hasOwnProperty(el.FormType)) {
                                $("#dd_modal_body_form_body").append(function (n) {
                                    return formGroupHtml_Render[el.FormType](el, 'Create');
                                });
                            }
                        });
                        $("#dd_modal_content_form").on("submit", function (event) {
                            event.preventDefault();
                            $.ajax({
                                type: "POST",
                                data: $(this).serialize(),
                                url: $("#dd_modal_content_form").attr("action"),
                                success: function (data) {
                                    console.log(data);
                                    console.log(data.IsSuccess);
                                    if (data.IsSuccess) {
                                        $("#kt_modal_dd").modal('toggle');
                                        ddObj[_key].ajax.reload(null, false);
                                    }
                                    else {
                                        swal.fire("Something happened", data.ErrorMsg, "error");
                                    }
                                },
                                error: function (xhr, error) {
                                    swal.fire("Something happened", "", "error");
                                }
                            });
                        });
                        $("#kt_modal_dd").modal();
                    }
                };
                ddObj[_key] = _tag_dd_datatables.DataTable({
                    responsive: true,
                    ajax: {
                        url: _getDataURL,
                        type: 'POST'
                    },
                    "order": [],
                    pageLength: Response.dataTableConfig.PageLength || _pageLength,
                    "dom": Response.dataTableConfig.DOM,
                    lengthMenu: [[5, 10, 20, 50, -1], [5, 10, 20, 50, "All"]],
                    language: {
                        "lengthMenu": "_MENU_",
                        "loadingRecords": "努力加载中...",
                        "zeroRecords": "无相关资料...",
                        "info": "_START_ ~ _END_, 共 _TOTAL_ 項",
                        "infoEmpty": "No records available",
                        "infoFiltered": "(filtered from _MAX_ total records)",
                        "search": "搜索:"
                    },
                    buttons: {
                        dom: {
                            container: {
                                tag: 'div',
                                className: 'group-class-name'
                            },
                            //buttonContainer: {
                            //    tag: 'span'
                            //},
                            button: {
                                tag: 'button',
                                className: 'btn  btn-sm'
                            },
                            buttonLiner: {
                                tag: null
                            }
                        },
                        buttons: prepareButton_Render
                    },
                    columns: Response.dataTableConfig.DataTablesColumns,
                    //data: _response.data,
                    columnDefs: [
                        {
                            targets: -1,
                            orderable: false,
                            render: _actionBTN_ColumnDefs
                        }
                    ]
                });
                //本模組内建「修改」的按鈕
                _tag_dd_datatables.on("click", ".dd_default_edit_fn", function (event) {
                    event.preventDefault();
                    var _id = $(this).data("id");
                    var _row = $(this).data("row");
                    $("#dd_modal_title").html("修改");
                    $("#dd_modal_body_title").html("");
                    //動態表单reset
                    $("#dd_modal_body_form_body").empty();
                    $("#dd_modal_content_form").attr('action', '');
                    $("#dd_modal_content_form").off('submit'); //remove event
                    if (ddFormRenderConfig[_key].formColumns.length === 0) {
                        swal.fire("DataTablesColumns 资料未设定 ", "请联络系统管理员!", "error");
                        return;
                    }
                    else {
                        $("#dd_modal_content_form").attr("action", "/" + ddFormRenderConfig[_key].controlerName + "/Ajax_Edit");
                    }
                    var data = ddObj[_key].rows().data();
                    ddFormRenderConfig[_key].formColumns.forEach(function (el) {
                        //console.log(el);
                        if (formGroupHtml_Render.hasOwnProperty(el.FormType)) {
                            $("#dd_modal_body_form_body").append(function (n) {
                                return formGroupHtml_Render[el.FormType](el, 'Update');
                            });
                        }
                        //console.log(_row);
                        //console.log(data[_row]);
                        if (data[_row].hasOwnProperty(el.data)) {
                            //console.log("columnName:" + el.data);
                            //console.log("value:" + data[_row][el.data]);
                            var _iptname = el.data;
                            var _value = data[_row][el.data];
                            var _type = el.FormType;
                            //console.log(_iptname);
                            //console.log(_value);
                            //console.log(_type);
                            if (_type === 'Key') {
                                $("#dd_modal_body_form_body").find("input:hidden[name='" + _iptname + "']").val(_value);
                            }
                            if (_type === 'Text') {
                                $("#dd_modal_body_form_body").find("input:text[name='" + _iptname + "']").val(_value);
                            }
                            if (_type === 'Int') {
                                var $radios = $("input:radio[name='" + _iptname + "']");
                                if ($radios.is(':checked') === false) {
                                    $radios.filter('[value=' + _value + ']').prop('checked', true);
                                }
                            }
                        }
                    });
                    $("#dd_modal_content_form").on("submit", function (event) {
                        event.preventDefault();
                        $.ajax({
                            type: "POST",
                            data: $(this).serialize(),
                            url: $("#dd_modal_content_form").attr("action"),
                            success: function (data) {
                                console.log(data);
                                console.log(data.IsSuccess);
                                if (data.IsSuccess) {
                                    $("#kt_modal_dd").modal('toggle');
                                    ddObj[_key].ajax.reload(null, false);
                                }
                                else {
                                    swal.fire("Something happened", data.ErrorMsg, "error");
                                }
                            },
                            error: function (xhr, error) {
                                swal.fire("Something happened", "", "error");
                            }
                        });
                    });
                    $("#kt_modal_dd").modal();
                });
                //本模組内建「删除」的按鈕
                _tag_dd_datatables.on("click", ".dd_default_del_fn", function (event) {
                    var _this = this;
                    event.preventDefault();
                    var _id = $(this).data("id");
                    var thisRowInfo = $(this).data("this-row-info");
                    Swal.fire({
                        //title: '要删除此资料吗?',
                        title: "请确认?",
                        //text: "资料一经删除将无法还原!",
                        html: "你要删除的資料是<br><strong>" + thisRowInfo + "</strong>",
                        showCancelButton: true,
                        confirmButtonColor: '#f43972',
                        confirmButtonText: '是，删除此资料!',
                        cancelButtonText: '取消',
                        cancelButtonColor: '#1dc9b7'
                    }).then(function (result) {
                        if (result.value) {
                            //刪除資料
                            var _id = $(_this).data('id');
                            $.ajax({
                                type: 'post',
                                url: '/' + _controlerName + '/Ajax_Del',
                                data: { ID: _id },
                                dataType: 'json',
                                success: function (data) {
                                    var _tempPage = ddObj[_key].page();
                                    ddObj[_key].ajax.reload(null, false);
                                    //ddObj[_key].on('init', function (e, settings, json) {
                                    //    console.log('Ajax event init. Returned data: ', json);
                                    //    ddObj[_key].page('next').draw('page');
                                    //});
                                    //var myInterval = setInterval(function () {
                                    //    console.log(ddObj[_key].state.loaded())
                                    //    if (ddObj[_key].state.loaded()) {
                                    //        clearInterval(myInterval);
                                    //        
                                    //    }
                                    //}, 100);
                                },
                                error: function (xhr, error) {
                                    swal.fire("Something happened", "请联络资讯单位 or 系统管理员!", "error");
                                }
                            });
                        }
                    });
                });
                //自訂按鈕
                _tag_dd_datatables.on("click", ".dd_fn", function (event) {
                    event.preventDefault();
                    var _fnName = $(this).data("my-fn-name");
                    var _id = $(this).data("id");
                    G_CustomizeFuncs[_fnName](_id, _key, $(this));
                });
                //子table，未来考量是否要拉到page页面上
                /* Formatting function for row details - modify as you need */
                function formatDetails9(d) {
                    //console.log(d.ID);
                    var _return = '';
                    $.ajax({
                        type: "POST",
                        url: "/CRM_eCoupon/AJAX_ListByMember",
                        data: { eMemberID: d.ID },
                        success: function (Response) {
                            if (Response.length === 0)
                                return;
                            var _dt = '';
                            _return = '<table class="subtable" cellpadding="5" cellspacing="0" border="0" style="margin:2rem 3rem;background-color: #efefef;">';
                            _return += '<tr><th width="90"><span class="kt-font-danger">发卷日</span></th><th width="90"><span class="kt-font-danger">到期日</span></th><th><span class="kt-font-danger">邀请码</span></th></tr>';
                            for (var i = 0; i < Response.length; i++) {
                                if (_dt !== Response[i].CreateDT) {
                                    if (i === 0) {
                                        _return += '<tr><td>' + Response[i].CreateDT + '</td><td><span class="kt-font-brand">' + Response[i].ExpirationDate + '</span></td><td>';
                                    }
                                    else {
                                        _return += '</td></tr><tr><td>' + Response[i].CreateDT + '</td><td><span class="kt-font-brand">' + Response[i].ExpirationDate + '</span></td><td>';
                                    }
                                }
                                _return += '<button type="button" class="btn_cno btn btn-success" data-coupon-no="' + Response[i].CouponNo + '">' + Response[i].CouponNo + '</button> ';
                                if (i === Response.length - 1) {
                                    _return += '</td></tr>';
                                }
                                _dt = Response[i].CreateDT;
                            }
                            _return += '</table>';
                            $("#c" + d.ID).html(_return);
                            $('.btn_cno').click(function () {
                                var _cNo = $(this).data("coupon-no");
                                var _modal = $('#kt_modal');
                                _modal.modal('toggle');
                                var scr = "https://chart.googleapis.com/chart?chs=280x280&cht=qr&chld=H&chl=" + _cNo;
                                $('#DDForm_body #qrImg').attr('src', scr);
                                $('#cno').html(_cNo);
                            });
                        },
                        error: function (jqXHR, exception) {
                            var msg = '';
                            if (jqXHR.status === 0) {
                                msg = 'Not connect.\n Verify Network.';
                            }
                            else if (jqXHR.status === 404) {
                                msg = 'Requested page not found. [404]';
                            }
                            else if (jqXHR.status === 500) {
                                msg = 'Internal Server Error [500].';
                            }
                            else if (exception === 'parsererror') {
                                msg = 'Requested JSON parse failed.';
                            }
                            else if (exception === 'timeout') {
                                msg = 'Time out error.';
                            }
                            else if (exception === 'abort') {
                                msg = 'Ajax request aborted.';
                            }
                            else {
                                msg = 'Uncaught Error.\n' + jqXHR.responseText;
                            }
                            swal.fire("Something happened", msg, "error");
                        }
                    });
                    return '<div id="c' + d.ID + '" style="margin:1rem; "><small class="kt-font-danger">无发卷资料!!</small></div>';
                }
                // Add event listener for opening and closing details
                _tag_dd_datatables.on('click', 'td.details-control.dd9', function () {
                    $(this).blur();
                    var tr = $(this).closest('tr');
                    var row = ddObj[_key].row(tr);
                    if (row.child.isShown()) {
                        // This row is already open - close it
                        row.child.hide();
                        tr.removeClass('shown');
                    }
                    else {
                        // Open this row
                        row.child(formatDetails9(row.data())).show();
                        tr.addClass('shown');
                    }
                });
                //子table，未来考量是否要拉到page页面上
                /* Formatting function for row details - modify as you need */
                function formatDetails30(d) {
                    var _return = '';
                    $.ajax({
                        type: "POST",
                        url: "/CRM_ExchangePoint4Gift/AJAX_ListByMember",
                        data: { eMemberID: d.ID },
                        success: function (Response) {
                            if (Response.length === 0)
                                return;
                            _return = '<table class="subtable" cellpadding="5" cellspacing="0" border="0" style="margin:2rem 3rem;background-color: #FFF;">';
                            _return += '<tr><th><span>兌換日期</span></th><th width="120" class="dt-center"><span">兌換點數</span></th><th><span>兌換項目</span></th><th width="120" class="dt-center"><span>市價</span></th></tr>';
                            for (var i = 0; i < Response.length; i++) {
                                _return += "<tr>\n                                            <td>" + Response[i].UsePointDT + "</td>\n                                            <td class=\"dt-center\">" + Response[i].UsePoint + "</td>\n                                            <td>" + Response[i].GiftName + "</td>\n                                            <td class=\"dt-center\">" + Response[i].Price + "</td>\n                                            </tr>";
                            }
                            _return += '</table>';
                            $("#c" + d.ID).html(_return);
                        },
                        error: function (jqXHR, exception) {
                            var msg = '';
                            if (jqXHR.status === 0) {
                                msg = 'Not connect.\n Verify Network.';
                            }
                            else if (jqXHR.status === 404) {
                                msg = 'Requested page not found. [404]';
                            }
                            else if (jqXHR.status === 500) {
                                msg = 'Internal Server Error [500].';
                            }
                            else if (exception === 'parsererror') {
                                msg = 'Requested JSON parse failed.';
                            }
                            else if (exception === 'timeout') {
                                msg = 'Time out error.';
                            }
                            else if (exception === 'abort') {
                                msg = 'Ajax request aborted.';
                            }
                            else {
                                msg = 'Uncaught Error.\n' + jqXHR.responseText;
                            }
                            swal.fire("Something happened", msg, "error");
                        }
                    });
                    return '<div id="c' + d.ID + '" style="margin:1rem; "><small class="kt-font-danger">无兌換紀錄!!</small></div>';
                }
                // Add event listener for opening and closing details
                _tag_dd_datatables.on('click', 'td.details-control.dd30', function () {
                    $(this).blur();
                    var tr = $(this).closest('tr');
                    var row = ddObj[_key].row(tr);
                    if (row.child.isShown()) {
                        // This row is already open - close it
                        row.child.hide();
                        tr.removeClass('shown');
                    }
                    else {
                        // Open this row
                        row.child(formatDetails30(row.data())).show();
                        tr.addClass('shown');
                    }
                });
            },
            error: function (jqXHR, exception) {
                var msg = '';
                if (jqXHR.status === 0) {
                    msg = 'Not connect.\n Verify Network.';
                }
                else if (jqXHR.status === 404) {
                    msg = 'Requested page not found. [404]';
                }
                else if (jqXHR.status === 500) {
                    msg = 'Internal Server Error [500].';
                }
                else if (exception === 'parsererror') {
                    msg = 'Requested JSON parse failed.';
                }
                else if (exception === 'timeout') {
                    msg = 'Time out error.';
                }
                else if (exception === 'abort') {
                    msg = 'Ajax request aborted.';
                }
                else {
                    msg = 'Uncaught Error.\n' + jqXHR.responseText;
                }
                swal.fire("Something happened", msg, "error");
            }
        });
    };
    return {
        //main function to initiate the module
        init: function () {
            $(".dd_datatables").each(function (index) {
                initTable($(this));
            });
        },
        reload: function () {
            dd.ajax.reload();
        },
        ddObj: function (getKey) {
            return ddObj[getKey];
        }
    };
}();
jQuery(document).ready(function () {
    //ddDatatablesDataSourceAjaxClient.init();
    ddDatatablesDataSourceAjaxClient.init();
    //自订事件 https://dotblogs.com.tw/wasichris/2015/08/17/153152
    //$(ddDatatablesDataSourceAjaxClient.worker()).on('datatablesOK', function () {
    //    console.log(99999);
    //    var __ddFormRenderConfig = ddDatatablesDataSourceAjaxClient.aaa();
    //    //console.log(__ddFormRenderConfig);
    //    //for (var prop in __ddFormRenderConfig) {
    //    //    console.log(prop + ':' + __ddFormRenderConfig[prop]);
    //    //}
    //});
    //ddDatatablesDataSourceAjaxClient.reload();
});
//# sourceMappingURL=ddSmartDatatables2.js.map