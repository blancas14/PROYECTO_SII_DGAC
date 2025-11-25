$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildPartialInterRatingPve();

    $("#frmSearchInterRatingPve").submit(function (e) {
        e.preventDefault();
        buildPartialInterRatingPve();
    });

    $("#frmSearchInterRatingPve").on("reset", function (e) {
        e.preventDefault();
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildPartialInterRatingPve();
    });
});

function buildPartialInterRatingPve() {
    $("#partialInterRatingPve").html("");

    var objData = {
        XID_INTER_RATING_PVE: $("#XID_INTER_RATING_PVE").val(),
        XID_ESTRUCTURA_EXAMEN_PVE: $("#XID_ESTRUCTURA_EXAMEN_PVE").val(),
        FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val(),
    };

    $.ajax({
        type: "GET",
        dataType: "html",
        url: "/PveInterRating/PartialInterRatingPve",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $("#partialInterRatingPve").html(data);
            desbloqObject();
        }
    });
}
