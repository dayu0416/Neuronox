$(document).ready(function () {
    $("#searchBTN").on("click", function () {
        if ($("#searchText").val().length > 0) {
            $("#searchForm").submit();
        }
    });

});