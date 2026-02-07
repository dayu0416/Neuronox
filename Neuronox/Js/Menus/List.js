
//const nestedQuery = '.nested-sortable';
//const root = document.getElementById('nestedDemo');

//function serialize(sortable) {
//    var serialized = [];
//    var children = [].slice.call(sortable.children);
//    for (var i in children) {
//        var nested = children[i].querySelector(nestedQuery);
//        serialized.push({
//            id: children[i].dataset['id'],
//            mydata: children[i].dataset['myOfDataBYear'],
//            children: nested ? serialize(nested) : null
//        });
//    }
//    return serialized;
//}

var _groupNameOnMoving = "";

$(document).ready(function () {
    var nestedSortables = $(".nested-sortable");

    // Loop through each nested sortable element
    for (var i = 0; i < nestedSortables.length; i++) {
        new Sortable(nestedSortables[i], {
            group: nestedSortables[i].dataset['sortableGroup'],
            handle: '.handle',
            animation: 150,
            fallbackOnBody: true,
            onSort: function (evt) {
                _groupNameOnMoving = evt.item.dataset['groupName'];
                evt.preventDefault();
                return;
            },
            onMove: function (/**Event*/evt, /**Event*/originalEvent) {
                // Example: https://jsbin.com/nawahef/edit?js,output
                //console.log(evt.dragged)
                //console.log(evt.willInsertAfter)
                //console.log(originalEvent)
                evt.dragged; // dragged HTMLElement
                evt.draggedRect; // DOMRect {left, top, right, bottom}
                evt.related; // HTMLElement on which have guided
                evt.relatedRect; // DOMRect
                evt.willInsertAfter; // Boolean that is true if Sortable will insert drag element after target by default
                originalEvent.clientY; // mouse position
                // return false; — for cancel
                // return -1; — insert before target
                // return 1; — insert after target
            },
            onEnd: function (/**Event*/evt) {
                //console.log("*** onEnd ***");
                //console.log(serialize(root));
                //console.log(evt.item.parentNode);

                //console.log(evt.item);
                //console.log(evt.item.dataset['id']);
                //console.log(evt.from);
                //console.log("from:" + evt.from.dataset['groupById']);
                //console.log(evt.to);
                //console.log("to:" + evt.to.dataset['groupById']);
                //var order = nestedSortables.toArray(); // use instance


                var qsString = "[data-group-by-id='" + evt.to.dataset['groupById'] + "']";

                console.log(qsString);

                var _beUpdateObj = {};
                _beUpdateObj.MenuID = evt.item.dataset['id'];
                console.log(_beUpdateObj.MenuID);
                _beUpdateObj.FromPMenuID = evt.from.dataset['groupById'];
                console.log(_beUpdateObj.FromPMenuID );
                _beUpdateObj.ToPMenuID = evt.to.dataset['groupById'];
                console.log(_beUpdateObj.ToPMenuID);
                _beUpdateObj.SameLayerOrderedMenuIdList = [];
                console.log(_beUpdateObj.SameLayerOrderedMenuIdList);

                var _to = Object;

                if (_groupNameOnMoving === "") return;//未觸發onSort時

                console.log(_groupNameOnMoving);


                var _nestedSortables = $("#" + _groupNameOnMoving + "Root");


                console.log(_nestedSortables);




                console.log("-----");
                if (evt.to.dataset['groupById'] !== undefined) {
                    _to = _nestedSortables[0].parentNode.querySelector(qsString);

                    //console.log(_nestedSortables[0]);

                    //console.log(_to);
                    //console.log("-----");
                } else {
                    _to = _nestedSortables[0];
                    //console.log(2);
                }


                //console.log(_to);

                if (_to) {
                    var _toChildren = _to.children;

                    for (i = 0; i < _toChildren.length; i++) {
                        _beUpdateObj.SameLayerOrderedMenuIdList.push(_toChildren[i].dataset['id']);
                    }

                }

                if (_beUpdateObj.SameLayerOrderedMenuIdList.length === 0) return;


                // 傳 javascript 的 Object literal syntax 至 MVC 後端
                // 1. Do not stringify the data before sending it, and do not set dataType to json.MVC can parse just fine with a collection of post parameters without the json serialization in your code.
                // 2. Omit the contentType, it is not necessary.WebAPI should autodetect this.You can leave it, but it's extraneous.
                $.ajax({
                    type: 'POST',
                    data: _beUpdateObj, // #1
                    url: '/Menus/Ajax_changeSortAndParent',
                    //contentType: 'application/json', #2
                    //dataType: 'json', #1
                    success: function (data) {

                        if (typeof data.IsSuccess === 'undefined') {
                            swal.fire("Something happened", "閒置過久，請重新登入!", "error");
                            return;
                        }
                        toastr.options = {
                            "closeButton": false,
                            "debug": false,
                            "newestOnTop": true,
                            "progressBar": false,
                            "positionClass": "toast-top-right",
                            "preventDuplicates": false,
                            "onclick": null,
                            "showDuration": "300",
                            "hideDuration": "1000",
                            "timeOut": "2000",
                            "extendedTimeOut": "500",
                            "showEasing": "swing",
                            "hideEasing": "linear",
                            "showMethod": "fadeIn",
                            "hideMethod": "fadeOut"
                        };

                        toastr.success("排序位置已儲存!");
                        //console.log(data);
                    },
                    error: function (xhr, error) {
                        swal.fire("Something happened", "", "error");
                    }
                });


                // dragged HTMLElement
                evt.to;    // target list
                evt.from;  // previous list
                evt.oldIndex;  // element's old index within old parent
                evt.newIndex;  // element's new index within new parent
                evt.oldDraggableIndex; // element's old index within old parent, only counting draggable elements
                evt.newDraggableIndex; // element's new index within new parent, only counting draggable elements
                evt.clone // the clone element
                evt.pullMode;  // when item is in another sortable: `"clone"` if cloning, `true` if moving
            }
            //onMove: event => {
                //console.log(event.related.classList + '<br>' + event.target.dataset['id'] + '<br>' + event.related.dataset['id']);
                //if (event.related.classList == 'list-group-item nested-3')
                //    return true;
                //else
                //     return false;

                //return !event.related.classList.contains('disabled');

            //}
        });
    }
});

var openCloseBTN = function (event) {
    $(this).closest(".dd-menu__head").next().slideToggle("fast");
    $(this).find("i").toggleClass("la-angle-up");
    $(this).find("i").toggleClass("la-angle-down");
};


var addChildBTN = function (event) {
    $("#menu_modal").find(".modal-title .EditMode").hide();
    $("#menu_modal").find(".modal-title .InsertMode").show();
    $("#menu_modal").find(".modal-title big").html($(this).data("name-text"));

    $("#menuForm")[0].reset();

    $("#menuForm").find("#InsertOrEdit").val("Create");

    $("#menuForm").find("#PMenuID").val($(this).data("p-menu-id"));
    $("#menuForm").find("#GroupName").val($(this).data("group-name"));
    $("#menuForm").find("#LayerLevel").val($(this).data("layer-level"));
};

var delBTN = function (event) {
    Swal.fire({
        title: "要删除此項目嗎?",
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
                url: '/Menus/Ajax_Del',
                data: { ID: _id },
                dataType: 'json',
                success: function (data) {
                    location.reload();
                },
                error: function (xhr, error) {
                    swal.fire("Something happened", "請聯絡資訊單位(數位發展部)", "error");
                }
            });

        }
    });
};


var editBTN = function (event) {

    $("#menu_modal").find(".modal-title .EditMode").show();
    $("#menu_modal").find(".modal-title .InsertMode").hide();
    $("#menu_modal").find(".modal-title big").html($(this).data("name-text"));


    $("#menuForm").find("#InsertOrEdit").val("Edit");

    var _id = $(this).data('id');
    $.ajax({
        type: 'post',
        url: '/Menus/Ajax_GetDetail',
        data: { ID: _id },
        dataType: 'json',
        success: function (returnData) {

            $("#menuForm").find("#MenuID").val(returnData.MenuID);
            $("#menuForm").find("#PMenuID").val(returnData.PMenuID);
            $("#menuForm").find("#GroupName").val(returnData.GroupName);
            $("#menuForm").find("#LayerLevel").val(returnData.LayerLevel);
            $("#menuForm").find("#Name_Text").val(returnData.Name_Text);
            $("#menuForm").find("#Name_Text_en").val(returnData.Name_Text_en);
            $("#menuForm").find("#Name_HTML").val(returnData.Name_HTML);
            $("#menuForm").find("#LayerLevel").val(returnData.LayerLevel);
            $("#menuForm").find("#A_Tag_Href").val(returnData.A_Tag_Href);
            $("#menuForm").find("#A_Tag_Target").val(returnData.A_Tag_Target);
            $("#menuForm").find("#IconClass").val(returnData.IconClass);

            $("#menuForm").find("input[name=IsActive][value=" + returnData.IsActive + "]").prop('checked', true);
            $("#menuForm").find("input[name=IsActive_en][value=" + returnData.IsActive_en + "]").prop('checked', true);


        },
        error: function (xhr, error) {
            swal.fire("Something happened", "請聯絡資訊單位", "error");
        }
    });
};

var roleSettingBTN = function (event) {

    $("#roleSettingModal").find(".modal-title big").html($(this).data("name-text"));
    $("#roleSettingModal").modal('toggle');
    $("#menuRoleForm")[0].reset();

    var _id = $(this).data('id');
    $("#menuRoleForm").find("#MenuID").val(_id);

    $.ajax({
        type: "POST",
        data: { ID: _id },
        dataType: 'json',
        url: "/Menus/Ajax_GetRolesOfTheMenu",
        success: function (data) {
            console.log(data);
            if (data.length > 0) {
                data.forEach(function (v) {
                    console.log(v.RoleID);
                    
                    $("#role" + v.RoleID).prop('checked', true);
                });
            } 
        },
        error: function (xhr, error) {
            swal.fire("Something happened", "", "error");
        }
    });



};

$(".openCloseBTN").on("click", openCloseBTN);
$(".addChildBTN").on("click", addChildBTN);
$(".delBTN").on("click", delBTN);
$(".editBtn").on("click", editBTN);
$(".roleSettingBTN").on("click", roleSettingBTN);


$("#menuForm").on("submit", function (event) {

    event.preventDefault();

    //if ($('input[name*=IsActive_en]:checked').val() === "1") {
    //    if ($.trim($("#Name_Text_en").val()) === "") {
    //        swal.fire("請輸入英文版之「選單文字」!!", "", "error");
    //        return;
    //    }
    //};



    if ($("#menuForm").find("#InsertOrEdit").val() === "") {
        alert("無法判定是否為「新增」或「刪除」！");
        return;
    }

    $.ajax({
        type: "POST",
        data: $(this).serialize(),
        url: "/Menus/Ajax_" + $("#menuForm").find("#InsertOrEdit").val(),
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



$("#menuRoleForm").on("submit", function (event) {
    event.preventDefault();


    $.ajax({
        type: "POST",
        data: $(this).serialize(),
        url: "/Menus/Ajax_UpdateRolesOfTheMenu",
        success: function (data) {
            console.log(data);
            if (data.IsSuccess) {
                $("#roleSettingModal").modal('toggle');
                
            } else {
                swal.fire("Something happened", data.ErrorMsg, "error");
            }
        },
        error: function (xhr, error) {
            swal.fire("Something happened", "", "error");
        }
    });
});

