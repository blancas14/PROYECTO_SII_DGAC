$(document).ready(function () {

    $('body').on("click", ".modalMTC", function () {

        var url = $(this).attr('data-url');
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

        $.get(url, function (data) {
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
            $(".modal-content").draggable({
                handle: ".modal-header",
                cursor: "move"
            });
        });

        //$.get(url, function (data) {
        //    $('.seccionModal').html(data);
        //    $('.contenedor').modal('show');
        //    $(".modal-content").draggable({
        //        handle: ".modal-header",
        //        cursor: "move"
        //    });
        //});

    });


    bootbox.setDefaults({
        locale: "es"
    });

    //$('body').on("click", ".modalSegundoMTC", function () {

    //    var url = $(this).attr('data-url');
    //    //$("").app
    //    $.get(url, function (data) {
    //        $('.seccionModalSegundo').html(data);
    //        $('.contenedorSegundo').modal('show');
    //        $(".modal-content").draggable({
    //            handle: ".modal-header", cursor: "move"
    //        })
    //    });
    //});

    //$.datepicker.regional['es'] =
    //{
    //    closeText: 'Cerrar',
    //    prevText: 'Previo',
    //    nextText: 'Próximo',

    //    monthNames: ['Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio',
    //    'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre'],
    //    monthNamesShort: ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun',
    //    'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'],
    //    monthStatus: 'Ver otro mes', yearStatus: 'Ver otro año',
    //    dayNames: ['Domingo', 'Lunes', 'Martes', 'Miércoles', 'Jueves', 'Viernes', 'Sábado'],
    //    dayNamesShort: ['Dom', 'Lun', 'Mar', 'Mie', 'Jue', 'Vie', 'Sáb'],
    //    dayNamesMin: ['Do', 'Lu', 'Ma', 'Mi', 'Ju', 'Vi', 'Sa'],
    //    dateFormat: 'dd/mm/yy', firstDay: 0,
    //    initStatus: 'Selecciona la fecha', isRTL: false
    //};

    //$.datepicker.setDefaults($.datepicker.regional['es']);

});