$(document).ready(function () {

    $("#ID_PERSONA_JURIDICA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                $("#divDepartamento").html('');
                if ($.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/DocumentoAmbiental/GetAerodromo',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            In_Persona_Juridica: $.trim($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorDatos", "ulListaErrorDatos", data.errores);
                            } else {

                                var l_Aerodromo = data.l_Aerodromo;

                                var lObjeto = [];
                                var multiselect = $("#ID_AERODROMO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_Aerodromo, function (index, value) {
                                    var Objeto = {
                                        value: value.XAERODROMO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#ID_AERODROMO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);


                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjeto = [];
                    var multiselect = $("#ID_AERODROMO").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#ID_AERODROMO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_AERODROMO").data("kendoComboBox").value()) != "" && $("#ID_AERODROMO").data("kendoComboBox").value() != null) {
                    var array = $("#ID_AERODROMO").data("kendoComboBox").value().split('^');
                    $("#divDepartamento").html(array[1]);
                } else {
                    $("#divDepartamento").html('');
                }
            }
        }
    });

    $("#btnSave").click(function () {

        if (validDatos()) {
            saveFormulario();
        }

    });

    $("#btnBack").bind("click", function () {
        url = "/DocumentoAmbiental/Bandeja";
        window.location = url;
    });

});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var flg_empresa = $("#FLG_EMPRESA").val();

    if (flg_empresa == "True") {

        if ($("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#ID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la empresa" }] });
            $("#ID_PERSONA_JURIDICA").data("kendoComboBox").focus();
        }

        if ($("#ID_AERODROMO").data("kendoComboBox").value() == null || $("#ID_AERODROMO").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_AERODROMO_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_AERODROMO": [{ ErrorMessage: "Debe seleccionar el Aeropuerto" }] });
            $("#ID_AERODROMO").data("kendoComboBox").focus();
        }

    } else {

        if ($("#ID_AERODROMO").data("kendoComboBox").value() == null || $("#ID_AERODROMO").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_AERODROMO_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_AERODROMO": [{ ErrorMessage: "Debe seleccionar el Aeropuerto" }] });
            $("#ID_AERODROMO").data("kendoComboBox").focus();
        }
    }


    if (flg) {
        $("#divErrorDatos").hide();
    }
    else {
        $("#divErrorDatos").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatos"></ul>');
        errorAddJS("divErrorDatos", "ulListaErrorDatos", objData)
    }
    return flg;
}

function saveFormulario() {

    var T_GENM_DOCUMENTO_AMBIENTAL = {
        XID_DOCUMENTO_AMBIENTAL: $("#XID_DOCUMENTO_AMBIENTAL").val(),
        XID_AERODROMO: $("#ID_AERODROMO").val(),
        DESC_DEPARTAMENTO: $("#divDepartamento").html(),
        ID_FORMATO_AMBIENTAL: $("#ID_FORMATO_AMBIENTAL").val(),
        ID_TIPO_FORMATO_AMBIENTAL: $("#ID_TIPO_FORMATO_AMBIENTAL").val(),
        ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").val()
    }
    console.log(T_GENM_DOCUMENTO_AMBIENTAL);

    var l_Informacion = [];
    $("#tblInformacion tr.recorrerInfo").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataInformacion = {            
            ID_INF_GENM_DOC_AMB: $(element).find("#ID_INF_GENM_DOC_AMB_" + ident).val(),
            XID_DOCUMENTO_AMBIENTAL: $("#XID_DOCUMENTO_AMBIENTAL").val(),
            ID_INFORMACION_AMBIENTAL: $(element).find("#ID_INFORMACION_AMBIENTAL_" + ident).val(),
            OBSERVACION: $(element).find("#OBSERVACION_" + ident).val()
        }
        l_Informacion.push(dataInformacion);

    });
    console.log(l_Informacion);

    var l_Contenido = [];
    $("#tblContenido tr.recorrerfila").each(function (index, element) {

        var ident = $(this).attr("identificador");

        var dataContenido = {            
            XID_DOCUMENTO_AMBIENTAL: $("#XID_DOCUMENTO_AMBIENTAL").val(),
            ID_CONTENIDO_FORMATO: $(element).find("#ID_CONTENIDO_FORMATO_" + ident).val(),
            ID_ITEM_DOCUMETO_AMBIENTAL: $(element).find("#ID_ITEM_DOCUMETO_AMBIENTAL_" + ident).val(),
            ID_TIPO_IMPACTO_AMBIENTAL: $(element).find("#ID_TIPO_IMPACTO_AMBIENTAL_" + ident).val(),
            ID_GRADO_AMBIENTAL: $(element).find("#ID_GRADO_AMBIENTAL_" + ident).val(),
            OBSERVACION: $(element).find("#OBSERVACION_" + ident).val()
        }
        l_Contenido.push(dataContenido);


    });
    console.log(l_Contenido);
    

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/DocumentoAmbiental/SaveDocumento',
        type: 'POST',
        data: JSON.stringify({
            o_T_GENM_DOCUMENTO_AMBIENTAL: T_GENM_DOCUMENTO_AMBIENTAL,
            list_Informacion: l_Informacion,
            list_Contenido: l_Contenido
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);

            if (!data.rpta) {
                errorAddModelo("divErrorContenido", "ulListaErrorContenido", data.errores);
            } else {
                $("#XID_DOCUMENTO_AMBIENTAL").val(data.Id_Documento_Ambiental);
                window.location = "/DocumentoAmbiental/Bandeja";
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });

}

function KeepAlive() {
    http_request = new XMLHttpRequest();
    http_request.open('GET', keepAliveUrl);
    http_request.send(null);
    //console.log(keepAliveUrl);
    //console.log(':)');
};
setInterval(KeepAlive, 200000);