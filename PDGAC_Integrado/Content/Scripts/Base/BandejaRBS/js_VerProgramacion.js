$(function () {

    $("#ID_ANO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#divErrorMensaje").hide();
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                
                $.ajax({
                    type: 'GET',
                    url: '/BandejaRBS/GetProgrmaacionBaseOma',
                    data: {
                        In_Ano: $.trim($("#ID_ANO").data("kendoComboBox").value()),
                        In_Mes: $.trim($("#ID_MES").data("kendoComboBox").value())
                    },
                    datatype: "html",
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        $('#divProgramacion').html(data);
                        desbloqObject();
                    },
                    error: function (request, status, error) {
                        console.log('error');
                        desbloqObject();
                    }
                });

            }
        }
    });

    $("#ID_MES").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#divErrorMensaje").hide();
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                
                $.ajax({
                    type: 'GET',
                    url: '/BandejaRBS/GetProgrmaacionBaseOma',
                    data: {
                        In_Ano: $.trim($("#ID_ANO").data("kendoComboBox").value()),
                        In_Mes: $.trim($("#ID_MES").data("kendoComboBox").value())
                    },
                    datatype: "html",
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        $('#divProgramacion').html(data);
                        desbloqObject();
                    },
                    error: function (request, status, error) {
                        console.log('error');
                        desbloqObject();
                    }
                });

            }
        }
    });

    $("#RegProgramacion").click(function () {

        if (valida()) {
            SaveProgramacion();
        }

    });

});


function SaveProgramacion() {

    var o_Datos = {
        XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS").val(),
        ID_ANO: $.trim($("#ID_ANO").data("kendoComboBox").value()),
        ID_MES: $.trim($("#ID_MES").data("kendoComboBox").value())
    };


    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/BandejaRBS/SaveProgramacionRBS",
        contentType: "application/json",
        data: JSON.stringify(o_Datos),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.Rpta) {
                errorAddModelo("divErrorMensaje", "ulListaErrorMensaje", data.Errors);
                desbloqObject();
            } else {
                $("#contenedor").modal('hide');                
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}

function valida() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#ID_ANO").data("kendoComboBox").value() == null || $("#ID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_ANO": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }
    if ($("#ID_MES").data("kendoComboBox").value() == null || $("#ID_MES").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_MES_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }
    


    if (flg) {
        $("#divErrorMensaje").hide();
    }
    else {
        $("#divErrorMensaje").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMensaje"></ul>');
        errorAddJS("divErrorMensaje", "ulListaErrorMensaje", objData)
    }

    return flg;
}
