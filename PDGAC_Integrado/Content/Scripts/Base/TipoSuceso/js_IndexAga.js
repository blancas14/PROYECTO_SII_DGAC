$(document).ready(function () {

    //cargar();
    /*
    $('ul.list-group li').click(function (e) {

        var titulo = $(this).attr('data-titulo');
        var identificador = $(this).attr('identificador');
        console.log(titulo);
        console.log(identificador);

        $('ul.list-group li.classpadre').removeClass("active");

        $(".classactive_" + titulo).addClass("active");

        var o_T_MAE_TITULO_SUCESO_NO = {
            ID_TITULO_SUCESO_NO : titulo,
            ORDEN: identificador
        }

        $.ajax({
            type: 'GET',
            url: '/TipoSuceso/Arbol',
            datatype: "html",
            data: o_T_MAE_TITULO_SUCESO_NO,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $('#treeview_' + identificador).html(data);
                desbloqObject();
            },
            error: function (request, status, error) {
                alert('error');
                desbloqObject();
            }
        });

    });
    */
});

$(document).on("click", "ul.list-group li", function () {
    var titulo = $(this).attr('data-titulo');
    var identificador = $(this).attr('identificador');
    var posicion = parseInt(identificador) + 1;

    console.log(titulo);
    console.log(identificador);
    console.log(posicion);



    $(".clase_" + identificador).each(function () {
        $(".clase_" + identificador).removeClass("active");
    });


    
    $(".classactive_" + titulo).addClass("active");

    $("#ID_TITULO_SUCESO_NO_" + identificador).val(titulo)
    $("#ID_TITULO_ORIGEN_" + posicion).val(titulo)
    

    var o_T_MAE_TITULO_SUCESO_NO = {
        ID_TITULO_SUCESO_NO: titulo,
        ORDEN: identificador
    }

    $.ajax({
        type: 'GET',
        url: '/TipoSuceso/Arbol',
        datatype: "html",
        data: o_T_MAE_TITULO_SUCESO_NO,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#treeview_' + posicion).html(data);
            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });



});

$(document).on("click", ".btnaddtreeview_1", function () {

    var identificadorx = $(this).attr('identificadorx');
    
    var cant = 0;
    var flag = 0;

    $(".clase_" + identificadorx).each(function () {
        if ($("ul.list-group li.clase_" + identificadorx).hasClass("active")) {
            cant = cant + 1;
        }
    });

    if (cant == 0) {
        flag = 0;
    } else {
        flag = 1;
    }
    
    var url = "/TipoSuceso/AgregarSuceso";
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

    var o_T_MAE_TITULO_SUCESO_NO = {
        ID_TITULO_SUCESO_NO: $("#ID_TITULO_SUCESO_NO_" + identificadorx).val(),
        FLG_BOTON: flag
    }

    $.ajax({
        url: url,
        data: o_T_MAE_TITULO_SUCESO_NO,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            desbloqObject();
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
        }
    });


});



$(document).on("click", ".btnaddtreeview_2", function () {

    var identificadorx = $(this).attr('identificadorx');
    //$("#ID_TITULO_SUCESO_NO_" + identificadorx).val(0);

    var cant = 0;
    var flag = 0;

    $(".clase_" + identificadorx).each(function () {
        if ($("ul.list-group li.clase_" + identificadorx).hasClass("active")) {
            cant = cant + 1;
        }
    });
    
    if (cant == 0) {
        flag = 0;
    } else {
        flag = 1;
    }

    var url = "/TipoSuceso/AgregarSuceso2";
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

    var o_T_MAE_TITULO_SUCESO_NO = {
        ID_TITULO_SUCESO_NO: $("#ID_TITULO_SUCESO_NO_" + identificadorx).val(),
        ID_TITULO_ORIGEN: $("#ID_TITULO_ORIGEN_" + identificadorx).val(),
        FLG_BOTON: flag
    }

    $.ajax({
        url: url,
        data: o_T_MAE_TITULO_SUCESO_NO,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            desbloqObject();
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
        }
    });


});


$(document).on("click", ".btnaddtreeview_3", function () {

    var identificadorx = $(this).attr('identificadorx');
    //$("#ID_TITULO_SUCESO_NO_" + identificadorx).val(0);

    var cant = 0;
    var flag = 0;

    $(".clase_" + identificadorx).each(function () {
        if ($("ul.list-group li.clase_" + identificadorx).hasClass("active")) {
            cant = cant + 1;
        }
    });

    if (cant == 0) {
        flag = 0;
    } else {
        flag = 1;
    }

    var url = "/TipoSuceso/AgregarSuceso3";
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

    var o_T_MAE_TITULO_SUCESO_NO = {
        ID_TITULO_SUCESO_NO: $("#ID_TITULO_SUCESO_NO_" + identificadorx).val(),
        ID_TITULO_ORIGEN: $("#ID_TITULO_ORIGEN_" + identificadorx).val(),
        FLG_BOTON: flag
    }

    $.ajax({
        url: url,
        data: o_T_MAE_TITULO_SUCESO_NO,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            desbloqObject();
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
        }
    });


});







