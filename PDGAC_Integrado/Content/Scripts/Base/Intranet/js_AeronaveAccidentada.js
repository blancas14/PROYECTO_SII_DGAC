$(document).ready(function () {

    $(window).load(function () {

        
        $("#XANO5").css("width", "100%").kendoComboBox({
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

        $("#XMES5").css("width", "100%").kendoComboBox({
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


    $("#btnGenerarReporte5").click(function () {
        fn_MostrarReporteAdminPA5();
    });


});

  
function fn_MostrarReporteAdminPA5() {

    if (validaReporteGeneralPA5()) {


        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin5',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                ano: $("#XANO5").data("kendoComboBox").value(),
                mes: $("#XMES5").data("kendoComboBox").value()

            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte5", "ulListaErrorReporte5", data.errores);

                } else {
                    $("#ajaxDiv5").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}

function validaReporteGeneralPA5() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XANO5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XANO5_listbox"]').parents("span").addClass("valError");
        objData.push({ "XANO5": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if ($("#XMES5").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XMES5_listbox"]').parents("span").addClass("valError");
        objData.push({ "XMES5": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }


    if (flg) {
        $("#divErrorReporte5").hide();
    }
    else {
        $("#divErrorReporte5").html('<strong>No se puede Mostrar el Reporte</strong><ul id="ulListaErrorReporte5"></ul>');
        errorAddJS("divErrorReporte5", "ulListaErrorReporte5", objData)
    }

    return flg;

}
