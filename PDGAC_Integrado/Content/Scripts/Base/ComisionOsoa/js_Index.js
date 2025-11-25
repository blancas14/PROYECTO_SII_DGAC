$(document).ready(function () {
   
    $("#ID_PERSONA_JURIDICA").css({ "width": "100%", "height": "auto" }).kendoMultiSelect({
        filter: "contains",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XPERSONAJURIDICA",
        change: function (e) {
            var url = "/PlanVigilanciaDetalleMes/ComboPersonaJuridicaAirOpe?XID_PERSONA_JURIDICA=" + this.value();
            $.getJSON(url, function (data) {
                var options = [];
                $.each(data.T_GENM_GIRO, function (i, item) {
                    options.push({
                        XGIRO: item.XGIRO,
                        DESCRIPCION: item.DESCRIPCION
                    });
                });
                var multiSelect = $("#XGIRO").data("kendoMultiSelect");
                multiSelect.setDataSource(options);
                multiSelect.value([]);
            });
        }
    });

    $("#XGIRO").css({ "width": "100%", "height": "auto" }).kendoMultiSelect({
        dataTextField: "DESCRIPCION",
        dataValueField: "XGIRO",
        filter: "contains"
    });

    $("#ID_ANO").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_MES").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

});

function validaSearchForm() {
    var valido = $("#ID_ANO").val() && $("#ID_MES").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Debe Seleccionar un Mes Valido");
        $.unblockUI();
        js_exit();
    }

    return valido;
}

function isTrue(obj) {
    if (obj == "") {
        return false;
    } else if (obj == null) {
        return false;
    } else if (obj == 0) {
        return false;
    } else if (obj === false) {
        return false;
    } else {
        return true;
    }
}