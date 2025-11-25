$(document).ready(function () {

    $("#ID_LISTA_VERIFICACION_DSA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#ID_DIMENSION_IDE").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#ID_SUBDIMENSION_IDE").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#btnRegistrar").click(function () {
        save();
    });


});


function save() {

    if (valida()) {
        console.log('15');
        var T_GEND_DIMENSION_SUBDIMENSION = {
            XID_DET_DIMENSION: $("#XID_DET_DIMENSION").val().trim(),
            ID_LISTA_VERIFICACION_DSA: $("#ID_LISTA_VERIFICACION_DSA").val().trim(),
            ID_DIMENSION_IDE: $("#ID_DIMENSION_IDE").val().trim(),
            ID_SUBDIMENSION_IDE: $("#ID_SUBDIMENSION_IDE").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/DimensionIDE/SaveDimSubDimensionIDE',
            type: 'POST',
            data: JSON.stringify({ objDetDimension: T_GEND_DIMENSION_SUBDIMENSION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGrid();

                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });


    }

}


function valida() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#ID_LISTA_VERIFICACION_DSA").data("kendoComboBox").value() == null || $("#ID_LISTA_VERIFICACION_DSA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_LISTA_VERIFICACION_DSA_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_LISTA_VERIFICACION_DSA": [{ ErrorMessage: "Debe seleccionar la lista verificación" }] })
    }

    if ($("#ID_DIMENSION_IDE").data("kendoComboBox").value() == null || $("#ID_DIMENSION_IDE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_DIMENSION_IDE_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_DIMENSION_IDE": [{ ErrorMessage: "Debe seleccionar la dimensión" }] })
    }

    if ($("#ID_SUBDIMENSION_IDE").data("kendoComboBox").value() == null || $("#ID_SUBDIMENSION_IDE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_SUBDIMENSION_IDE_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_SUBDIMENSION_IDE": [{ ErrorMessage: "Debe seleccionar la dimensión" }] })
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