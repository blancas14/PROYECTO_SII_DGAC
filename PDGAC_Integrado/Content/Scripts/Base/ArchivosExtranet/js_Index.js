$(document).ready(function () {
   
    //cargarDocumentos();

    $("#btnGestionarArchivos").click(function () {

        modalAjaxRequestGet2("/ArchivosExtranet/NewArchivo", "", "", "");

    });

    $("#X_PERSONA_JURIDICA").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $('#documentos').html('');
            if ($("#X_PERSONA_JURIDICA").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);

            }
 

        }
    });

    $('#txtRazonSocial').typeahead({
        minLength: 1,
        source: function (query, process) {

            return $.ajax({
                datatype: 'json',
                url: '/ArchivosExtranet/ListarEmpresa',
                type: 'GET',
                contentType: "application/json",
                data: { filtro: query },
                beforeSend: function () {
                    //$("#span_consulta").show();
                },
                success: function (data) {
                    //$("#span_consulta").hide();
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });

                    });
                    return process(dato);
                }
            });

        },
        displayText: function (item) { return item.label; },
        updater: function (item) {
            $("#txtId_RazonSocial").val(item.value);
            return item.label;                
        },
        afterSelect: function (item) {
            
            cargarDocumentos();
            
        }

    });

    $("#txtRazonSocial").keyup(function (e) {
        
        if (e.keyCode == 13) {
            if ($("#txtRazonSocial").val() == "") {

                $("#txtId_RazonSocial").val('');
                cargarDocumentos();

            }
            
            

        }
    });

    $("#btnBuscar").click(function () {
        cargarDocumentos()
    });

    $("#btnDeleteArchivos").click(function () {
        EliminarArchivoMasivo();
    });

    $("#btnDescargarArchivo").click(function () {
        DescargarArchivos();
    });

});



function cargarDocumentos() {

    $.ajax({
        url: '/ArchivosExtranet/ListarArchivoExtranet?Id_Empresa=' + $.trim($("#X_PERSONA_JURIDICA").data("kendoMultiSelect").value().join()),
        dataType: 'html',
        success: function (data) {
            $('#documentos').html(data);
        }
    });

}

function EliminarArchivoMasivo() {

    if (validaArchivo()) {

        bootbox.confirm("¿Esta seguro de eliminar los archivos seleccionadas?", function (result) {
            if (result) {

                var l_archivos = [];
                $('input[name*="chkArchivos"]').each(function () {
                    if ($(this).is(':checked')) {

                        var idx = $(this).val();

                        var T_GENM_ARCHIVO_EXTRANET = {
                            XID_ARCHIVO_EXTRANET: idx
                        }

                        l_archivos.push(T_GENM_ARCHIVO_EXTRANET);
                    }
                });

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/ArchivosExtranet/DeleteArcgivosMasivo',
                    type: 'POST',
                    data: JSON.stringify({
                        l_archivos: l_archivos
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            cargarDocumentos();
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
    }


}

function validaArchivo() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var l_archivos = [];
    $('input[name*="chkArchivos"]').each(function () {
        if ($(this).is(':checked')) {
            l_archivos.push($(this).val());
        }
    });

    if (l_archivos.length == 0) {
        flg = false;
        objData.push({ "chkArchivos": [{ ErrorMessage: "Debe Seleccionar al menos un archivo" }] })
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

function DescargarArchivos() {


    var l_archivos = [];
    $('input[name*="chkArchivos"]').each(function () {
        if ($(this).is(':checked')) {

            var idx = $(this).val();

            var T_GENM_ARCHIVO_EXTRANET = {
                XID_ARCHIVO_EXTRANET: idx
            }

            l_archivos.push(T_GENM_ARCHIVO_EXTRANET);
        }
    });

    var cant = l_archivos.length;
    console.log(l_archivos);

    console.log(cant);

    if (cant == 1) {
        var id = l_archivos[0].XID_ARCHIVO_EXTRANET;
        console.log(id);

        var Index = l_archivos[0].XID_ARCHIVO_EXTRANET;
        var strRuta = "/ArchivosExtranet/DescargarArchivo?";

        strRuta += "Index=" + Index;
        window.open(strRuta);

    }else{
        bootbox.alert("Seleccione solo un archivo para descargar");
    }

    
}