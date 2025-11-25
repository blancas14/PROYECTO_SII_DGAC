$(function () {
    $("#btnReturn").on("click", function (e) {
        e.preventDefault();
        if ($("#TIPO_AMBITO").val() === "NACIONAL") 
            $(location).attr("href", "BandejaPVN");
        else 
            $(location).attr("href", "BandejaPVI");
    });
});