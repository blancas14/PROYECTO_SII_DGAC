$(document).ready(function () {

    $("#btnReporteInspector").submit(function (e) {
        e.preventDefault();
        fn_GenerarReporte();
    });


    $("#XIDINSPECTOR").css("width", "100%").kendoComboBox({
        dataTextField: "FULLNAME_PERSONA_NATURAL",
        dataValueField: "XIDINSPECTOR",
        filter: "contains"
    });

});

function fn_GenerarReporte() {
    if (validaReporte()) {
        var Inspector = $("#XIDINSPECTOR").data("kendoComboBox").value();

        $.ajax({
            datatype: 'json',
            url: '/Inspector/VerReporteCargos',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Inspector: Inspector
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                } else {
                    ViewReport("ReporteInspector", data.beReporte);
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }

}

function validaReporte() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XIDINSPECTOR").data("kendoComboBox").value() == null || $("#XIDINSPECTOR").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XIDINSPECTOR_listbox"]').parents("span").addClass("valError");
        objData.push({ "XIDINSPECTOR": [{ ErrorMessage: "Debe seleccionar un inspector como mínimo" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;

}
