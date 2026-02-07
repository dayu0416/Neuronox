
var g_fixBtnSetTop = function (getData_phno) {
    var _btnSet = getData_phno.parent().find(".btnSet")[0];
    _btnSet.style.top = getData_phno[0].getBoundingClientRect().y - 22 + 'px';
}

document.body.onscroll = function () {
    $('[data-phno]').each(function () {
        var _elm = $(this);
        g_fixBtnSetTop(_elm);
    });
}
var _fixBtnSetTopTimer = setInterval(function () {
    $('[data-phno]').each(function () {
        var _elm = $(this);
        g_fixBtnSetTop(_elm);
    });
}, 800);


$('[data-phno]').each(function () {
    var _elm = $(this);
    //console.log(_elm.data('phno'))
    //console.log(_elm.data('lang'))
    //console.log(_elm.html())

    $.ajax({
        type: 'post',
        url: '/BE_PartialHTML/Ajax_InitByNo_MID',
        data: { No: _elm.data('phno'), MenuID: _elm.data('mid'), HTML: _elm.html() },
        dataType: 'json',
        success: function (returnData) {
            if (returnData.IsSuccess) {
                console.log(returnData.ErrorMsg + ' (' + _elm.data('phno') + ')');
            }
        },
        error: function (xhr, error) {
            console.log("Something happened，請聯絡資訊單位:" + _elm.data('phno'));
        }
    });


    _elm.wrap("<div class='editing'></div>");
    _elm.parent(".editing").append("<div class='btnSet'><span class='hint'></span><button class='rebornBtn'>初始內容</button><button class='redoBtn'>放棄修改</button><button class='moreBtn'>...</button><button class='saveBtn'>Save</button></div>");
    _elm.parent(".editing").append("<div class='redoHtml'></div>");
    _elm.parent().find(".redoHtml").html(_elm.html());

    g_fixBtnSetTop(_elm);
    


    _elm.attr("contenteditable", "true");

    _elm.on("input", function () {
        $(this).parent().css("background-color", "#ffd6d680");
        $(this).parent().find(".btnSet").css("display", "block");


        //console.log($(this).data('lang'))
        //console.log($(this).html());
    });

    _elm.parent().find(".btnSet .redoBtn").on("click", function () {
        if (confirm("確定要放棄這次的修改嗎？\n*畫面上已修改之 HTML 內容將重置!")) {
            _elm.html(_elm.parent().find(".redoHtml").html());
            _elm.parent().css("background-color", "");

            _elm.parent().find(".moreBtn").css("display", "inline");
            _elm.parent().find(".rebornBtn, .redoBtn").css("display", "none");

            _elm.parent().find(".btnSet").css("display", "none");
        }
    });

    _elm.parent().find(".btnSet .saveBtn").on("click", function () {

        if ($.trim(_elm.html()).length === 0) {
            alert('請先輸入內容！');
            return;
        }

        $.ajax({
            type: 'post',
            url: '/BE_PartialHTML/Ajax_UpdateByNo_MID',
            data: { No: _elm.data('phno'), MenuID: _elm.data('mid'), Lang: _elm.data('lang'), HTML: $.trim(_elm.html()) },
            dataType: 'json',
            success: function (returnData) {
                if (returnData.IsSuccess) {
                    _elm.parent().css("background-color", "");
                    _elm.parent().find(".btnSet").css("display", "none");
                }
            },
            error: function (xhr, error) {
                alert("請重新登入!\n\n若登入後仍見此訊息者\n請聯絡程式開發人員!");
            }
        });
    });

    _elm.parent().find(".btnSet .rebornBtn").on("click", function () {

        if (!confirm("確定要調用初始的預設內容嗎？\n*畫面上已修改之 HTML 內容將捨棄!")) return;

        $.ajax({
            type: 'post',
            url: '/BE_PartialHTML/Ajax_GetInitHTMLByNo_MID',
            data: { No: _elm.data('phno'), MenuID: _elm.data('mid') },
            dataType: 'json',
            success: function (returnData) {
                _elm.html(returnData);
            },
            error: function (xhr, error) {
                alert("請重新登入!\n\n若登入後仍見此訊息者\n請聯絡程式開發人員!");
            }
        });
    });

    _elm.parent().find(".btnSet .moreBtn").on("click", function () {
        $(this).css("display", "none");
        $(this).parent().find(".rebornBtn, .redoBtn").css("display", "inline");
    });
});
