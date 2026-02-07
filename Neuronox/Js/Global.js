
//https://stackoverflow.com/questions/19491336/get-url-parameter-jquery-or-how-to-get-query-string-values-in-js
//assuming the URL is http://dummy.com/?technology=jquery&blog=jquerybyexample.
//var tech = d_getUrlParameter('technology');
//var blog = d_getUrlParameter('blog');
var d_getUrlParameter = function (sParam) {
    var sPageURL = window.location.search.substring(1),
        sURLVariables = sPageURL.split('&'),
        sParameterName,
        i;

    for (i = 0; i < sURLVariables.length; i++) {
        sParameterName = sURLVariables[i].split('=');

        if (sParameterName[0] === sParam) {
            return sParameterName[1] === undefined ? true : decodeURIComponent(sParameterName[1]);
        }
    }
};

//將 active中選單的父層給張開
$(document).ready(function () {
    $("#kt_aside_menu .kt-menu__item--active").parents("li").addClass('kt-menu__item--open');
    $("#kt_aside_menu .kt-menu__item--active").parents("li").addClass('kt-menu__item--here');
});