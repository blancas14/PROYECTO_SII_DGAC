$(document).ready(function () {

    var obj = $("#txtIdRepositorio").val();

    crearRepositorio(obj);
    //listarCarpetas();

});
/*
function listarCarpetas() {

    $.ajax({
        type: 'POST',
        url: '/RepoFile/ListarCarpetas',
        datatype: "json",
        contentType: "application/json",
        data: JSON.stringify({
            Index: ""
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
    console.log(data);
    var tree = JSON.parse(data);

    $('#tree').treeview({
        data: tree,
        //enableLinks: true,
        showBorder: false,
        expandIcon: "glyphicon glyphicon-folder-close",
        collapseIcon: "glyphicon glyphicon-folder-open",
        selectable: false,
        highlightSelected: false
    });

    $('#tree').treeview('expandAll', { silent: true });
}
*/
function crearRepositorio(obj) {

    //$('#XID_AULA').val(id)
    //console.log($("#XID_AULA").val());

    $.ajax({
        type: 'GET',
        url: '/RepoFile/File?Index=' + obj,
        datatype: "html",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#divRepositorio').html(data);
            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });


}

$(document).on("dblclick", "#divRepositorio .item", function () {
    var item = $(this);
    console.log('11');
    var obj = item.attr('data-uid');
    console.log(obj);
    crearRepositorio(obj);
    /*if (item.hasClass('folder')) {
        addressBar.val(item.attr('data-path'));
        update();
    }*/
});

$(document).on("click", "#divRepositorio .item", function () {
    $('.item').removeClass('item-selected');
    var item = $(this);
    console.log('1d1');
    $(this).closest('.item').addClass('item-selected');
   
});

$(document).on("contextmenu", "#divRepositorio .item[data-uid]", function (e) {
    e.preventDefault();
    var obj = $(this).attr('data-uid');
    console.log(obj);

    $("#context-menu-adicional").hide();

    // Mostrar el menú contextual en la posición de la página
    $("#context-menu").css({
        top: e.pageY + "px",
        left: e.pageX + "px"
    }).show();

    // Asignar el objeto actual a una variable global para su uso posterior
    currentObject = obj;
});

$(document).on("click", function (e) {
    if (!$(e.target).closest("#context-menu").length) {
        $("#context-menu").hide();
        $("#context-menu-adicional").hide();
        console.log('01');
    }
    
});


$(document).on("click", "#context-menu li", function () {
    var option = $(this).attr("id");
    console.log(option);
    var folderId = $("#divRepositorio .item[data-uid]").data("uid");
    console.log(folderId);

    switch (option) {
        case "upload-file":
            // Lógica para subir un archivo
            break;
        case "open-folder":
            // Lógica para abrir la carpeta
            break;
        case "rename-folder":
            // Lógica para cambiar el nombre de la carpeta
            break;
    }

    // Ocultar el menú contextual después de la acción
    $("#context-menu").hide();
    $("#context-menu-adicional").hide();
});

// Evento contextmenu para el contenedor #divRepositorio
$(document).on("contextmenu", "#divRepositorio", function (e) {
    // Evitar el menú contextual predeterminado del navegador
    e.preventDefault();

    // Verificar si se hizo clic en una carpeta
    var isFolder = $(e.target).closest('.item').length > 0;

    // Obtener el data-uid de la carpeta si se hizo clic en una carpeta
    var folderId = isFolder ? $(e.target).closest('.item').data('uid') : null;

    // Mostrar el menú contextual adicional si no se hizo clic en una carpeta
    if (!isFolder) {
        // Obtener las coordenadas del clic derecho
        var x = e.clientX;
        var y = e.clientY;

        // Ocultar el menú contextual principal si está visible
        $("#context-menu").hide();
        $("#context-menu-adicional").hide();

        // Mostrar el menú contextual adicional en las coordenadas del clic derecho
        mostrarMenuContextualAdicional(x, y, folderId);
    }
});

// Función para mostrar el menú contextual adicional
function mostrarMenuContextualAdicional(x, y, folderId) {
    // Mostrar el menú contextual adicional en las coordenadas especificadas
    $("#context-menu-adicional").css({
        top: y + "px",
        left: x + "px"
    }).show();
    console.log('aa');
}

function registerArchivo(idx) {

    console.log(idx);
    //var urlx = '/RepositorioOps/CargarArchivoAdmin';

    //var url = urlx + '?Index=' + idx;
    //var divModal = $(this).attr('data-div');
    //var divContenedor = $(this).attr('data-contenedor');

    //var seccionModal = ".seccionModal";
    //var seccionContenedor = ".contenedor";

    //if (divModal) {
    //    seccionModal = "#" + divModal;
    //}

    //if (divContenedor) {
    //    seccionContenedor = "#" + divContenedor;
    //}

    //$.ajax({
    //    url: url,
    //    beforeSend: function () {
    //        bloquoteObject();
    //    },
    //    success: function (data) {
    //        desbloqObject();
    //        $(seccionModal).html(data);
    //        $(seccionContenedor).modal('show');
    //    }
    //});

}