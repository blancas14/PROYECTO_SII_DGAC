$(document).ready(function () {

    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();


    cargarDocumentos();

    $("#btnGestionarArchivos").click(function () {

        modalAjaxRequestGet2("/RepositorioProyecto/CargarArchivoAdmin", "", "", "");

    });

    $("#btnBuscarArchivos").click(function () {
        if (validDatos()) {
            if (validFecha()) {
                cargarDocumentos();
            }
        }
    });

    $('#txtArchivo').bind('keypress', function (e) {

        if (e.keyCode == 13) {
            if (validDatos()) {
                if (validFecha()) {
                    cargarDocumentos();
                }
            }
        }
    });

    //$("#treeview").kendoTreeView();
});


function abrirArchivo(idx) {

    var array = idx.split('^');

    var idx = array[0];
    var extension = array[1]
    //console.log(idx);
    //console.log(array[1]);

    var url = '/RepositorioProyecto/ObtenerArchivoFisico?Index=' + idx;

    $("#vistaPrevia").html("");
    if (extension == "pdf") {
        $("<iframe id='viewer' style='width:100%;height:100% !important' allowfullscreen webkitallowfullscreen></iframe>").attr('src', "/ViewerJS/#" + url).appendTo('#vistaPrevia').load(function () {
            $(this).contents().find('#download').css("display", "none");
            $(this).contents().find('#documentName').css("display", "none");
            $(this).contents().find('#toolbarRight').css("display", "none");
            $(this).contents().find('#pageNumberLabel').css("display", "none");
            $(this).contents().find('#pageNumber').css("display", "none");
            $(this).contents().find('#numPages').css("display", "none");
        });
    } else {
        $("#vistaPrevia").html("No hay ninguna vista previa disponible");
    }

};

function descargarArchivo(idx) {
    var array = idx.split('^');

    var idx = array[0];

    window.open("/RepositorioProyecto/ObtenerArchivoFisico?Index=" + idx, "_blank");
}

function eliminarArchivo(idx, filename) {

    var array = idx.split('^');

    var idx = array[0];
    var extension = array[1]

    bootbox.confirm("¿Esta seguro que desea eliminar el archivo seleccionado?.", function (res) {
        if (res) {


            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/RepositorioProyecto/EliminarArchivo',
                type: 'POST',
                data: JSON.stringify({ Index: idx }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {
                        cargarDocumentos();
                        abrirArchivo('1^');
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


function cargarDocumentos() {

    $.ajax({
        type: 'POST',
        url: '/RepositorioProyecto/ListarArchivos',
        datatype: "json",
        contentType: "application/json",
        data: JSON.stringify({
            In_Texto: $("#txtArchivo").val()
            , str_fec_ini: $('#txtFechaIni').val()
            , str_fec_fin: $('#txtFechaFin').val()
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            TreeArchivos(data.data);

            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });


}

function TreeArchivos(data) {

    var tree = JSON.parse(data);

    $('#tree').treeview({
        data: tree,
        showBorder: false,
        expandIcon: "glyphicon glyphicon-folder-close",
        collapseIcon: "glyphicon glyphicon-folder-open",
        selectable: false,
        highlightSelected: false,
        levels: 1,
        onNodeExpanded: function (event, node) {

        },
        onNodeCollapsed: function (event, node) {

        }
    });
}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaIni").parents("span").addClass("valError");
        objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha inicio valida" }] })
    }
    if ($("#txtFechaFin").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "Debe ingresar una fecha fin valida" }] })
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

function validFecha() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() > $("#txtFechaFin").data("kendoDatePicker").value()) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "La Fecha Fin no dene ser menor que la Fecha Inicio" }] })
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

function registerArchivo(idx) {

    console.log(idx);
    var urlx = '/RepositorioProyecto/CargarArchivoAdmin';

    var url = urlx + '?Index=' + idx;
    var divModal = $(this).attr('data-div');
    var divContenedor = $(this).attr('data-contenedor');

    var seccionModal = ".seccionModal";
    var seccionContenedor = ".contenedor";

    if (divModal) {
        seccionModal = "#" + divModal;
    }

    if (divContenedor) {
        seccionContenedor = "#" + divContenedor;
    }

    $.ajax({
        url: url,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            desbloqObject();
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
        }
    });

}