$(document).ready(function () {
   
    $('[data-toggle="tooltip"]').tooltip();

    cargarDocumentos();

    $("#XID_ANO").kendoComboBox({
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

    $("#XID_TIPO_ARCHIVO_EXTRANET").kendoComboBox({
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
                if ($("#XID_TIPO_ARCHIVO_EXTRANET").data("kendoComboBox").value() == $("#txtPruebaExtranet").val())
                {

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/ArchivosExtranet/ListarOficio',
                        type: 'POST',
                        data: JSON.stringify({
                            Id_Ano: $("#XID_ANO").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var l_Oficios = data.l_Oficios;

                                var lObjetoPJ = [];
                                var multiselectPJ = $("#XID_OFICIO_INSPECCION_PS").data("kendoComboBox");
                                multiselectPJ.setDataSource(lObjetoPJ);
                                multiselectPJ.value([]);

                                lObjetoPJ.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_Oficios, function (index, value) {
                                    var Objeto = {
                                        value: value.XID_OFICIO_INSPECCION_PS,
                                        text: value.SIGLAS_OFICIO
                                    }
                                    lObjetoPJ.push(Objeto);
                                });

                                multiselect = $("#XID_OFICIO_INSPECCION_PS").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoPJ);
                                multiselect.value([]);

                                $("#DivOficioPS").show();
                            }

                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });

                } else {

                    var lObjetoPJ = [];
                    var multiselectPJ = $("#XID_OFICIO_INSPECCION_PS").data("kendoComboBox");
                    multiselectPJ.setDataSource(lObjetoPJ);
                    multiselectPJ.value([]);

                    $("#DivOficioPS").hide();
                }
            }
        }
    });

    $("#XID_OFICIO_INSPECCION_PS").kendoComboBox({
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

    $("#btnGestionarArchivos").click(function () {

        saveArchivo();

    });

    

});

function cargarDocumentos() {

    $.ajax({
        url: '/ArchivosExtranet/ListarArchivoExtranet',
        dataType: 'html',
        success: function (data) {
            $('#documentos').html(data);
        }
    });

}

function saveArchivo() {
    if (validaArchivoAvsec()) {
        var formData = new FormData();

        var totalFiles = document.getElementById("ARCHIVO").files.length;

        for (var i = 0; i < totalFiles; i++) {
            var file = document.getElementById("ARCHIVO").files[i];
            formData.append("Documento_Adjunto", file);
        }
                
        formData.append("TIPO_ARCHIVO", 2);        
        formData.append("XID_ANO", $("#XID_ANO").val());
        formData.append("XID_TIPO_ARCHIVO_EXTRANET", $("#XID_TIPO_ARCHIVO_EXTRANET").val());
        formData.append("DESCRIPCION_ANO", $("#XID_ANO option:selected").text());
        formData.append("XID_OFICIO_INSPECCION_PS", $("#XID_OFICIO_INSPECCION_PS").val());
        console.log(formData);
        
        $.ajax({
            type: 'POST',
            url: '/ArchivosExtranet/FileDiscrepancia',
            data: formData,
            datatype: 'json',
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();                
            },
            success: function (data) {                
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {
                    $('#ARCHIVO').val('');
                    cargarDocumentos();
                    
                }
                desbloqObject();
            }
        });
        
    }
}



function validaArchivoAvsec() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");

    var filex = document.getElementById("ARCHIVO").files[0];
    var tipo_prueba = $("#txtPruebaExtranet").val();
    //console.log(filex);
    if ($("#XID_ANO").data("kendoComboBox").value() == null || $("#XID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }        
    if ($("#XID_TIPO_ARCHIVO_EXTRANET").data("kendoComboBox").value() == null || $("#XID_TIPO_ARCHIVO_EXTRANET").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_ARCHIVO_EXTRANET_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_ARCHIVO_EXTRANET": [{ ErrorMessage: "Debe seleccionar el tipo de archivo" }] })
    } else {
        if ($("#XID_TIPO_ARCHIVO_EXTRANET").data("kendoComboBox").value() == tipo_prueba)
        {
            if ($("#XID_OFICIO_INSPECCION_PS").data("kendoComboBox").value() == null || $("#XID_OFICIO_INSPECCION_PS").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XID_OFICIO_INSPECCION_PS_listbox"]').parents("span").addClass("valError");
                objData.push({ "XID_OFICIO_INSPECCION_PS": [{ ErrorMessage: "Debe seleccionar un oficio" }] })
            }
        }
    }
    if ($("#ARCHIVO").val().trim() == "") {
        flg = false;
        objData.push({ "ARCHIVO": [{ ErrorMessage: "Debe adjuntar un archivo" }] })
    }
    else {
        if (filex.size > 5242880) {
            flg = false;
            objData.push({ "ARCHIVO": [{ ErrorMessage: "El Archivo adjunto no debe superar los 5MB" }] })

        }
        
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
