$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildPartialEstructuraPartePve();

    $("#frmSearchEstructuraPartePve").submit(function (e) {
        e.preventDefault();
        buildPartialEstructuraPartePve();
    });

    $("#frmSearchEstructuraPartePve").on("reset", function (e) {
        e.preventDefault();
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildPartialEstructuraPartePve();
    });
});

function buildPartialEstructuraPartePve() {
    $("#partialEstructuraPartePve").html("");

    var objData = {
        XID_ESTRUCTURA_EXAMEN_PVE: $("#XID_ESTRUCTURA_EXAMEN_PVE").val(),
        FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val()
    };

    $.ajax({
        type: "GET",
        dataType: "html",
        url: "/PveEstructuraParte/PartialEstructuraPartePve",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $("#partialEstructuraPartePve").html(data);
        },
        complete: function (xhr, status) {
            desbloqObject();
        }
    });
}
