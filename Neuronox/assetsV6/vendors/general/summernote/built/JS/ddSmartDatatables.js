'use strict';
var ddDatatablesDataSourceAjaxClient = function () {
    var prepareRender = {
        IsClosed: function (data, type, full, meta) {
            var status = {
                0: { 'title': 'opened', 'class': 'kt-badge--success' },
                1: { 'title': 'closed', 'class': 'kt-badge--warning' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="kt-badge ' + status[data]["class"] + ' kt-badge--inline kt-badge--pill">' + status[data].title + '</span>';
        },
        Gender: function (data, type, full, meta) {
            var status = {
                1: { 'title': '男', 'class': 'kt-badge--info' },
                2: { 'title': '女', 'class': 'kt-badge--danger' }
            };
            if (typeof status[data] === 'undefined') {
                return data;
            }
            return '<span class="kt-badge ' + status[data]["class"] + ' kt-badge--inline kt-badge--pill">' + status[data].title + '</span>';
        }
    };
    var actionColumnDefsPrepareRender = {
        _Default: function (data, type, full, meta) {
            return "\n                        <span class=\"dropdown\">\n                            <a href=\"#\" class=\"btn btn-sm btn-clean btn-icon btn-icon-md\" data-toggle=\"dropdown\" aria-expanded=\"true\">\n                              <i class=\"la la-ellipsis-h\"></i>\n                            </a>\n                            <div class=\"dropdown-menu dropdown-menu-right\">\n                                <a href=\"#\" class=\"dropdown-item dd_edit\" data-id=\"" + full.ID + "\"><i class=\"la la-edit\"></i> Edit Details</span>\n                                <a href=\"#\" class=\"dropdown-item dd_del\" data-id=\"" + full.ID + "\"><i class=\"la la-trash\"></i> Delete It!</a>\n                            </div>\n                        </span>\n                        ";
        },
        CRM_eMember_DataTables_Config_Data_A: function (data, type, full, meta) {
            return "\n                        <span class=\"dropdown\">\n                            <a href=\"#\" class=\"btn btn-sm btn-clean btn-icon btn-icon-md\" data-toggle=\"dropdown\" aria-expanded=\"true\">\n                              <i class=\"la la-ellipsis-h\"></i>\n                            </a>\n                            <div class=\"dropdown-menu dropdown-menu-right\">\n                                <a href=\"#\" class=\"dropdown-item dd_edit\" data-id=\"" + full.ID + "\"><i class=\"la la-edit\"></i> \u81EA\u8A02\u7FA9\u529F\u80FD1</a>\n                                <a href=\"#\" class=\"dropdown-item dd_del\" data-id=\"" + full.ID + "\"><i class=\"la la-trash\"></i> \u81EA\u8A02\u7FA9\u529F\u80FD2</a>\n                                <a href=\"#\" class=\"dropdown-item dd_edit\" data-id=\"" + full.ID + "\"><i class=\"la la-edit\"></i> \u81EA\u8A02\u7FA9\u529F\u80FD3</a>\n                                <a href=\"#\" class=\"dropdown-item dd_del\" data-id=\"" + full.ID + "\"><i class=\"la la-trash\"></i> \u81EA\u8A02\u7FA9\u529F\u80FD4</a>\n                            </div>\n                        </span>\n                        ";
        }
    };
    //https://datatables.net/reference/option/dom
    var prepareDOMString = "<'row'<'col-sm-12 col-md-6'l><'col-sm-12 col-md-6'f>>" +
        "<'row'<'col-sm-12'tr>>" +
        "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>";
    var initTable = function (_tag_dd_datatables, _response) {
        //DOM 準備
        if (_response.dataTableConfig.DOM === null) {
            _response.dataTableConfig.DOM = prepareDOMString;
        }
        //最後一欄：ACTION 欄位的設定（此欄位為本模組必要項目）
        var _actionBTN_ColumnDefs = null;
        var _key = _response.dataTableConfig.ControllerName + '_' + _response.dataTableConfig.ActionName;
        if (_key in actionColumnDefsPrepareRender) {
            _actionBTN_ColumnDefs = actionColumnDefsPrepareRender[_key];
        }
        else {
            _actionBTN_ColumnDefs = actionColumnDefsPrepareRender['_Default'];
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
        _response.dataTableConfig.DataTablesColumns.forEach(function (el) {
            if (el.data in prepareRender) {
                el.render = prepareRender[el.data];
            }
        });
        _tag_dd_datatables.DataTable({
            responsive: true,
            //ajax: {
            //    url: '/Clinic/DataTables_List',
            //    //url: '/test.htm',
            //    type: 'POST'
            //},
            pageLength: _response.dataTableConfig.PageLength,
            "dom": _response.dataTableConfig.DOM,
            lengthMenu: [[5, 10, 50, -1], [5, 10, 50, "All"]],
            columns: _response.dataTableConfig.DataTablesColumns,
            data: _response.data,
            columnDefs: [
                {
                    targets: -1,
                    orderable: false,
                    render: _actionBTN_ColumnDefs
                }
            ]
        });
    };
    var getData = function (_tag_dd_datatables) {
        var _controlerName = _tag_dd_datatables.data("controllers");
        var _actionName = _tag_dd_datatables.data("action");
        var _toGetDataURL = '/' + _controlerName + '/' + _actionName;
        $.ajax({
            type: "POST",
            url: _toGetDataURL,
            success: function (Response) {
                initTable(_tag_dd_datatables, Response);
            },
            error: function (xhr, error) {
                swal.fire("Something happened", "", "error");
            }
        });
    };
    var CRUD = function (_tag_dd_datatables, _controler) {
    };
    return {
        //main function to initiate the module
        init: function () {
            $(".dd_datatables").each(function (index) {
                getData($(this));
                CRUD($(this), $(this).data("controllers"));
            });
        }
    };
}();
jQuery(document).ready(function () {
    //ddDatatablesDataSourceAjaxClient.init();
    ddDatatablesDataSourceAjaxClient.init();
    _tag_dd_datatables.on("click", ".dd_edit", function (event) {
        event.preventDefault();
        console.log($(this).data("id"));
        alert('dd_edit');
        getData;
    });
    _tag_dd_datatables.on("click", ".dd_del", function (event) {
        event.preventDefault();
        console.log($(this).data("id"));
        alert('dd_del');
    });
});
//# sourceMappingURL=ddSmartDatatables.js.map