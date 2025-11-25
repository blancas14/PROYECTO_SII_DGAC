$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildPartialSeccionRatingForm();

    $("#frmSearchSeccionRatingForm").submit(function (e) {
        e.preventDefault();
        buildPartialSeccionRatingForm();
    });

    $("#frmSearchSeccionRatingForm").on("reset", function (e) {
        e.preventDefault();
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildPartialSeccionRatingForm();
    });
});

function buildPartialSeccionRatingForm() {
    $("#partialSeccionRatingForm").html("");

    var objData = {
        XID_RATING_FORM_PVE: $("#XID_RATING_FORM_PVE").val(),
        XID_ESTRUCTURA_EXAMEN_PVE: $("#XID_ESTRUCTURA_EXAMEN_PVE").val(),
        FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val(),
    };

    $.ajax({
        type: "GET",
        dataType: "html",
        url: "/PveRatingForm/PartialRatingFormPve",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $("#partialSeccionRatingForm").html(data);
        },
        complete: function (xhr, status) {
            desbloqObject();
        }
    });
}
