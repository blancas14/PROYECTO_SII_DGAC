$(document).ready(function () {
    $("#FECHA_NACIMIENTO").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
    $("#FECHA_APENDICE_B").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();
    $("#FECHA_INSTRUCTOR_ACRED").css({ "width": "100%", "heigth": "auto" }).kendoDatePicker();

    $("#XTIPODOCUMENTO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_NACIONALIDAD").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    //if ($("#XID_OPERADOR_DRONES").val() === " ") {
        
    //} else {
    //    $("#XTIPODOCUMENTO").data("kendoComboBox").enable(false);
    //    $('#NUMERO_DOCUMENTO').prop('readonly', true);
    //}
        
    
    //$("#FECHA_ACREDITACION").data("kendoDatePicker").enable(false);

});



$("#btnRegistrarOperador").bind("click", function () {
    if (validDatosOperador()) {
        
        var T_GENM_OPERADOR = {
            ID_OPERADOR_DRONES: 0,

            XTIPODOCUMENTO: $("#XTIPODOCUMENTO").data("kendoComboBox").value(),
            NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val().trim(),

            NOMBRE_OPERADOR: $("#NOMBRE_OPERADOR").val().trim(),
            DIRECCION: $("#DIRECCION").val().trim(),
            XID_NACIONALIDAD: $("#XID_NACIONALIDAD").data("kendoComboBox").value(),
            FECHA_NACIMIENTO: $("#FECHA_NACIMIENTO").val(),
            FECHA_APENDICE_B: $("#FECHA_APENDICE_B").val(),
            PROFESION_OCUPACION: $("#PROFESION_OCUPACION").val().trim(),
            DEPARTAMENTO: $("#DEPARTAMENTO").val().trim(),
            PROVINCIA: $("#PROVINCIA").val().trim(),
            DISTRITO: $("#DISTRITO").val().trim(),
            MODELORPAS: $("#MODELORPAS").val().trim(),
            CORREO: $("#CORREO").val().trim(),
            TELEFONO: $("#TELEFONO").val().trim(),

            INSTRUCTOR_NOMBRE: $("#INSTRUCTOR_NOMBRE").val().trim(),
            INSTRUCTOR_ACREDITACION: $("#INSTRUCTOR_ACREDITACION").val().trim(),
            FECHA_INSTRUCTOR_ACRED: $("#FECHA_INSTRUCTOR_ACRED").val(),

            AEROCLUB_NOMBRE: $("#AEROCLUB_NOMBRE").val().trim(),
            AEROCLUB_DEPARTAMENTO: $("#AEROCLUB_DEPARTAMENTO").val().trim(),
            AEROCLUB_PROVINCIA: $("#AEROCLUB_PROVINCIA").val().trim(),
            AEROCLUB_DISTRITO: $("#AEROCLUB_DISTRITO").val().trim(),

            FLG_ESTADO: false,
            XID_OPERADOR_DRONES: $("#XID_OPERADOR_DRONES").val().trim()
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Drones/SaveOperador',
            type: 'POST',
            data: JSON.stringify({ objOperador : T_GENM_OPERADOR }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorOperador", "ulListaErrorOperador", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    CargarGridDrones();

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


function validDatosOperador() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#NUMERO_DOCUMENTO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar el numero documento" }] })
    }
    if ($("#NOMBRE_OPERADOR").val().trim() == "") {
        flg = false;
        objData.push({ "NOMBRE_OPERADOR": [{ ErrorMessage: "Debe ingresar el nombre del operador" }] })
    }
    if ($("#DIRECCION").val().trim() == "") {
        flg = false;
        objData.push({ "DIRECCION": [{ ErrorMessage: "Debe ingresar la dirección del operador" }] })
    }
    if ($("#XID_NACIONALIDAD").data("kendoComboBox").value() == null || $("#XID_NACIONALIDAD").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_NACIONALIDAD_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_NACIONALIDAD": [{ ErrorMessage: "Debe seleccionar la nacionalidad" }] })
    }

    if (flg) {
        $("#divErrorOperador").hide();
    }
    else {
        $("#divErrorOperador").html('<strong>No se puede grabar</strong><ul id="ulListaErrorOperador"></ul>');
        errorAddJS("divErrorOperador", "ulListaErrorOperador", objData)
    }

    return flg;
}