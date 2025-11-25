$(function () {

    $("#tabs a").on("click", function (e) {
        e.preventDefault();

        bloquoteModal();

        var url = $(this).attr('data-url');
        $(location).attr("href", url);

        desbloqModal();

    });

    $("#btnProgramacion").click(function () {

        modalAjaxRequestGet("/BandejaRBS/VerProgramacion", "", "", "");

    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaRBS/Index";
        window.location = url;
    });


});

