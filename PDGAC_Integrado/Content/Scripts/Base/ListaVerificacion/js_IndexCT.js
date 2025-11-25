$(document).ready(function () {


    $("#txtCT").css("width", "100%").kendoComboBox({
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


    $("#btnSeleccionarCT").click(function () {
        var ct = $("#txtCT").val();
       

        if (ct == "") {
            bootbox.alert("Seleccione la coordinación técnica");
        }
        else {
            
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/ListaVerificacionDSA/getCoordinacion',
                type: 'POST',
                data: JSON.stringify({ In_CT: ct }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    if (data.rpta) {                        
                        window.location = "/ListaVerificacionDSA/Index";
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

