$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_USUARIO_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        dataValueField: "XID_USUARIO_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_CATEGORIA_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CATEGORIA_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    buildPartialExamenTeoricoPve();

    $("#frmSearchExamenTeoricoPve").submit(function (e) {
        e.preventDefault();
        buildPartialExamenTeoricoPve();
    });

    $("#frmSearchExamenTeoricoPve").on("reset", function (e) {
        e.preventDefault();
        $("#XID_USUARIO_PVE").data("kendoComboBox").value("");
        $("#XID_CATEGORIA_PVE").data("kendoComboBox").value("");
        buildPartialExamenTeoricoPve();
    });

    $.connection.hub.start().done(function () {
        console.log('Now connected, connection ID=' + $.connection.hub.id);
    }).fail(function () {
        console.log('Could not Connect!');
    });
});

function updateExamenTeoricoPve(connectionId, code, type) {
    var controlMaquinaHub = $.connection.controlMaquinaHub;
    if (type == 3) {
        controlMaquinaHub.server.enableExamenTeoricoTo(connectionId, code);
    }
    if (type == 6) {
        controlMaquinaHub.server.finishExamenTeoricoTo(connectionId);
    }
}

function cancelExamenTeoricoPve(connectionId) {
    var controlMaquinaHub = $.connection.controlMaquinaHub;
    controlMaquinaHub.server.cancelExamenTeoricoTo(connectionId);
}

//setInterval(function () {
//    $(".quiz.active").each(function (index) {
//        var objData = {
//            ID_ESTADO_EXAMEN_PVE: $("[name='ID_ESTADO_EXAMEN_PVE']", $(this)).val(),
//            XFECHA_EVALUACION: $("[name='XFECHA_EVALUACION']", $(this)).val()
//        };
//        if (objData.XFECHA_EVALUACION <= moment().format("YYYYMMDDHHmm")) {
//            $(this).find(".controls").show();
//            $(this).removeClass("active");
//            $(this).find(".step").html("PENDIENTE");
//            // activar al usuario el boton
//        }
//    });
//}, 1000);

function buildPartialExamenTeoricoPve() {
    $("#partialExamenTeoricoPve").html("");

    var objData = {
        XID_USUARIO_PVE: $("#XID_USUARIO_PVE").val(),
        XID_CATEGORIA_PVE: $("#XID_CATEGORIA_PVE").val()
    };
    console.log(objData);
    $.ajax({
        type: "GET",
        dataType: "html",
        url: "/PveMonitoreoExamTeorico/PartialExamenTeoricoPve",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $("#partialExamenTeoricoPve").html(data);
        },
        complete: function (xhr, status) {
            desbloqObject();
        }
    });
}


