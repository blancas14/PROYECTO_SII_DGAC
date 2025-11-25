$(document).ready(function () {

   
    $("#FECHA_OFICIO").kendoDatePicker();

    if ($("#FECHA_OFICIO").data("kendoDatePicker").value() == null || $("#FECHA_OFICIO").val() == "01/01/1900") {
        $("#FECHA_OFICIO").data("kendoDatePicker").value("");
        $("#FECHA_OFICIO").val('');
    }

    

    $("#btnRegFechaDiscrepancia").bind("click", function () {

        if (validDatosFechaDis()) {


            var T_GENM_OFICIO_INSPECCION = {
                FECHA_OFICIO: $("#FECHA_OFICIO").val().trim(),
                XID_OFICIO_INSPECCION: $("#XID_OFICIO_INSPECCION").val().trim()

            }

            console.log(T_GENM_OFICIO_INSPECCION);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/OficioInspeccion/ActualizaFechaDiscrep',
                type: 'POST',
                data: JSON.stringify({ objOficioInspeccion: T_GENM_OFICIO_INSPECCION }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorFechDis", "ulListaErrorFechDis", data.errores);
                    } else {

                        $("[data-dismiss=modal]").trigger({ type: "click" });
                        $("#btnGenerarMostrarInsp").click();
                        

                    }

                    desbloqObject();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });

        }
    });

    
       
});




function validDatosFechaDis() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_OFICIO").data("kendoDatePicker").value() == null || $("#FECHA_OFICIO").val().trim() == "") {
        flg = false;        
        objData.push({ "FECHA_OFICIO": [{ ErrorMessage: "Debe ingresar una fecha valida" }] })
    }
    

    if (flg) {
        $("#divErrorFechDis").hide();
    }
    else {
        $("#divErrorFechDis").html('<strong>No se puede grabar</strong><ul id="ulListaErrorFechDis"></ul>');
        errorAddJS("divErrorFechDis", "ulListaErrorFechDis", objData)
    }

    return flg;

}


