$(document).ready(function () {

    cargarGridcolorOjo();

    $(window).load(function () {

        $("#descripcion").focus();






        $("#addNewInfraccion").click(function () {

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

        });


        $("#addInicioRuta").click(function () {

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

        });


    });
});

function cargarGridcolorOjo() {

    $("#gridRuta").html('');

    var dataSource = new kendo.data.DataSource({
        data: [
        {
            dato1: "3",
            dato2: "VICE MINISTERIO DE TRANSPORTE",
            dato3: "20/11/2016",
            dato4: "JUNTA DE INFRACCIONES",
            dato5: "10/11/2016"
        },
        {
            dato1: "2",
            dato2: "ASESORIA TECNICA",
            dato3: "05/11/2016",
            dato4: "VICE MINISTERIO DE TRANSPORTE",
            dato5: "15/10/2016"
        },
        {
            dato1: "1",
            dato2: "JUNTA DE INFRACCIONES AEREO",
            dato3: "10/10/2016",
            dato4: "ASESORIA TECNICA",
            dato5: "05/10/2016"
        }]
    })

    var grid = $("#gridRuta").kendoGrid({

        dataSource: dataSource,
        //dataSource: '',
        /*dataSource: new kendo.data.DataSource({
            data: [
            {
                dato1: "123",
                dato2: "2016",
                dato3: "LAN PERU",
                dato4: "12/10/2016",
                dato5: "Activo"
            },
            {
                dato1: "123",
                dato2: "2016",
                dato3: "LAN PERU",
                dato4: "12/10/2016",
                dato5: "Activo"
            },
            {
                dato1: "123",
                dato2: "2016",
                dato3: "LAN PERU",
                dato4: "12/10/2016",
                dato5: "Activo"
            }]
        }),*/
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        height: 300,
        columns: [
            {
                title: "PASO",
                width: 50,
                field: "dato1"
            }, {
                title: "AREA ORIGEN",
                width: 150,
                field: "dato2"
            }, {
                title: "F. INGRESO",
                width: 70,
                field: "dato3"
            }, {
                title: "AREA DESTINO",
                width: 150,
                field: "dato4"
            }, {
                title: "F. ENVIO",
                width: 70,
                field: "dato5"
            }]
    }).data("kendoGrid");

}