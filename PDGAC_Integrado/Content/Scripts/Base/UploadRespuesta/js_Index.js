$(document).ready(function () {

    $("#ID_ANO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_MES").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#btnGenerar").click(function () {

        obtenerInspeccion();
        
    });


});

function obtenerInspeccion() {
    var o_Datos = {
        ID_ANO: $.trim($("#ID_ANO").data("kendoComboBox").value()),
        ID_MES: $.trim($("#ID_MES").data("kendoComboBox").value())        
    }
    console.log(o_Datos);
    $.ajax({
        type: 'GET',
        url: '/UploadRespuesta/VerInspeccion',
        data: o_Datos,
        datatype: "html",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#divInspeccion').html(data);
            desbloqObject();


            initCalendario();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });


}