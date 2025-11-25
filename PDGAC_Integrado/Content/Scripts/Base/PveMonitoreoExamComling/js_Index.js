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

    $("#XID_EXAMEN_COMLING_PVE").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_EXAMEN_COMLING_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    buildPartialEvaluacionComlingPve();

    $("#frmSearchEvaluacionComlingPve").submit(function (e) {
        e.preventDefault();
        buildPartialEvaluacionComlingPve();
    });

    $("#frmSearchEvaluacionComlingPve").on("reset", function (e) {
        e.preventDefault();
        $("#XID_USUARIO_PVE").data("kendoComboBox").value("");
        $("#XID_EXAMEN_COMLING_PVE").data("kendoComboBox").value("");
        buildPartialEvaluacionComlingPve();
    });

    $.connection.hub.start().done(function () {
        console.log('Now connected, connection ID=' + $.connection.hub.id);
    }).fail(function () {
        console.log('Could not Connect!');
    });
});

function enableEvaluacionComling(connectionId, code) {
    var controlMaquinaHub = $.connection.controlMaquinaHub;
    controlMaquinaHub.server.enableEvaluacionComlingTo(connectionId, code);
}

function finishEvaluacionComling(connectionId) {
    var controlMaquinaHub = $.connection.controlMaquinaHub;
    controlMaquinaHub.server.finishEvaluacionComlingTo(connectionId);
}

function cancelEvaluacionComling(connectionId) {
    var controlMaquinaHub = $.connection.controlMaquinaHub;
    controlMaquinaHub.server.cancelEvaluacionComlingTo(connectionId);
}

function buildPartialEvaluacionComlingPve() {
    $("#partialEvaluacionComlingPve").html("");

    var objData = {
        XID_USUARIO_PVE: $("#XID_USUARIO_PVE").val(),
        XID_EXAMEN_COMLING_PVE: $("#XID_EXAMEN_COMLING_PVE").val()
    };

    $.ajax({
        type: "GET",
        dataType: "html",
        url: "/PveMonitoreoExamComling/PartialEvaluacionComlingPve",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $("#partialEvaluacionComlingPve").html(data);
        },
        complete: function (xhr, status) {
            desbloqObject();
        }
    });
}
