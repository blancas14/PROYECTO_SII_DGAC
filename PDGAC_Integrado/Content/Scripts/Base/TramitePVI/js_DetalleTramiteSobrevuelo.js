$(function () {
    $("#btnReturn").on("click", function (e) {
        e.preventDefault();
        $(location).attr("href", "IndexSobrevuelo");
    });
});