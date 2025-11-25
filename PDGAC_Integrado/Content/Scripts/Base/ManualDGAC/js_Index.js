$(document).ready(function () {

   
    CargarManual();


});

function CargarManual() {
    
    $.ajax({
        type: 'POST',
        url: '/ManualDGAC/ListarManual',
        datatype: "json",
        contentType: "application/json",        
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


function abrirArchivo(idx) {

    var url = '/ManualDGAC/ObtenerArchivoFisico?Index=' + idx;

    $("#vistaPrevia").html("");

    $("<iframe id='viewer' style='width:100%;height:100% !important' allowfullscreen webkitallowfullscreen></iframe>").attr('src', "/ViewerJS/#" + url).appendTo('#vistaPrevia').load(function () {
        $(this).contents().find('#download').css("display", "none");
        $(this).contents().find('#documentName').css("display", "none");
        $(this).contents().find('#toolbarRight').css("display", "none");
        $(this).contents().find('#pageNumberLabel').css("display", "none");
        $(this).contents().find('#pageNumber').css("display", "none");
        $(this).contents().find('#numPages').css("display", "none");
    });

};
function descargarArchivo(idx) {
    
    window.open("/ManualDGAC/ObtenerArchivoFisico?Index=" + idx, "_blank");
}

