$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_PERSONA_JURIDICA").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XID_PERSONA_JURIDICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_RAP_CERTI_OFI").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_RAP_CERTI_OFI",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_CIUDAD").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CIUDAD",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XFECHA_EXPEDICION_DESDE").css("width", "100%").kendoDatePicker();

    $("#XFECHA_EXPEDICION_HASTA").css("width", "100%").kendoDatePicker();

    $("#frmSearchRptCertiOfiEmpresa").submit(function (e) {
        e.preventDefault();
        buildPartialRptCertiOfiEmpresa();
    });

    $("#frmSearchRptCertiOfiEmpresa").on("reset", function (e) {
        e.preventDefault();
        $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value("");
        $("#XID_RAP_CERTI_OFI").data("kendoComboBox").value("");
        $("#XID_CIUDAD").data("kendoComboBox").value("");
        $("#XFECHA_EXPEDICION_DESDE").data("kendoDatePicker").value("");
        $("#XFECHA_EXPEDICION_HASTA").data("kendoDatePicker").value("");
        $("#ESTADO_TODOS").prop("checked", true);
        $("#partialRptCertiOfiEmpresa").html("");
    });
});

function buildPartialRptCertiOfiEmpresa() {
    $("#partialRptCertiOfiEmpresa").html("");

    var objData = {
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
        XID_RAP_CERTI_OFI: $("#XID_RAP_CERTI_OFI").val(),
        XID_CIUDAD: $("#XID_CIUDAD").val(),
        XFECHA_EXPEDICION_DESDE: $("#XFECHA_EXPEDICION_DESDE").val(),
        XFECHA_EXPEDICION_HASTA: $("#XFECHA_EXPEDICION_HASTA").val(),
        FLG_VIGENTE: $("input[name=FLG_VIGENTE]:checked").val()
    };

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/CertiOfiReporteAdmin/RptCertiOfiEmpresa",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                showErrorModelState("frmSearchRptCertiOfiEmpresa", data.Errors);
            } else {
                removeErrorModelState("frmSearchRptCertiOfiEmpresa");
                ViewReport("partialRptCertiOfiEmpresa", data.Message);
            }
            desbloqObject();
        }
    });
}
