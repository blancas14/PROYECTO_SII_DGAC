$(document).ready(function () {

    

    $("#XTIPO_ARCHIVO").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    $("#ID_ARCHIVO_ORIGEN").kendoComboBox({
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
        }
    });

});

function validDatosTipoArchivo() {
    var Id = $("#XID_TIPO_ARCHIVO_EXTRANET").val();

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (Id == "") {
        if ($("#XTIPO_ARCHIVO").data("kendoMultiSelect").value() == null || $("#XTIPO_ARCHIVO").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="XTIPO_ARCHIVO_taglist XTIPO_ARCHIVO_listbox"]').parent("div").addClass("valError");
            objData.push({ "XTIPO_ARCHIVO": [{ ErrorMessage: "Debe seleccionar el tipo de archivo" }] })
        }
    } else {
        if ($("#ID_ARCHIVO_ORIGEN").data("kendoComboBox").value() == null || $("#ID_ARCHIVO_ORIGEN").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_ARCHIVO_ORIGEN_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_ARCHIVO_ORIGEN": [{ ErrorMessage: "Debe seleccionar el tipo de archivo" }] })
        }
    }
    if (flg) {
        $("#divErrorTipoArchivo").hide();
    }
    else {
        $("#divErrorTipoArchivo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipoArchivo"></ul>');
        errorAddJS("divErrorTipoArchivo", "ulListaErrorTipoArchivo", objData)
    }

    return flg;
}


$("#btnRegistrarTipoArchivo").bind("click", function () {
    var Id = $("#XID_TIPO_ARCHIVO_EXTRANET").val();
    

    if (validDatosTipoArchivo()) {

        if (Id == "") {
            var T_MAE_TIPO_ARCHIVO_EXTRANET = {
                DESCRIPCION: $("#DESCRIPCION").val().trim(),
                FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
                ID_USUARIO_REG: null,
                FEC_REG: null,
                ID_USUARIO_ACT: null,
                FEC_ACT: null,
                XID_TIPO_ARCHIVO_EXTRANET: $("#XID_TIPO_ARCHIVO_EXTRANET").val().trim(),
                XID_TIPO_ARCHIVO: $.trim($("#XTIPO_ARCHIVO").data("kendoMultiSelect").value().join())

            }
        }else{
            var T_MAE_TIPO_ARCHIVO_EXTRANET = {
                DESCRIPCION: $("#DESCRIPCION").val().trim(),
                FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
                ID_USUARIO_REG: null,
                FEC_REG: null,
                ID_USUARIO_ACT: null,
                FEC_ACT: null,
                XID_TIPO_ARCHIVO_EXTRANET: $("#XID_TIPO_ARCHIVO_EXTRANET").val().trim(),
                XID_TIPO_ARCHIVO: $.trim($("#ID_ARCHIVO_ORIGEN").data("kendoComboBox").value())

            }
        }
        

        console.log(T_MAE_TIPO_ARCHIVO_EXTRANET);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoArchivoExtranet/SaveTipoArchivo',
            type: 'POST',
            data: JSON.stringify({ objTipoArchivoExtranet: T_MAE_TIPO_ARCHIVO_EXTRANET }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorTipoArchivo", "ulListaErrorTipoArchivo", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridTipoArchivoExtranet();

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