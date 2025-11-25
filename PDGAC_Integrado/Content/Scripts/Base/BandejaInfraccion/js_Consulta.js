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

    $("#gridPersonal").html('');

    var dataSource = new kendo.data.DataSource({
        data: [
        {
            dato1: "DNI",
            dato2: "43717835",
            dato3: "ABAB HARTOG ALEJANDRO",
            dato4: "",
            dato5: "MASCULINO",
        },
        {
            dato1: "DNI",
            dato2: "43673763",
            dato3: "ABAD BARBIS CARLOS JOSE VICTOR",
            dato4: "01/11/1963",
            dato5: "MASCULINO"
        },
        {
            dato1: "CARNET EXT.",
            dato2: "001354795",
            dato3: "ABAD MATAS ARIADNA",
            dato4: "16/10/1987",
            dato5: "FENEMINO"
        }]
    })

    var grid = $("#gridPersonal").kendoGrid({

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
                title: "Tipo Doc",
                width: 50,
                field: "dato1"
            }, {
                title: "N° Documento",
                width: 150,
                field: "dato2"
            }, {
                title: "Persona",
                width: 70,
                field: "dato3"
            }, {
                title: "Fec. Nacimiento",
                width: 150,
                field: "dato4"
            }, {
                title: "Sexo",
                width: 70,
                field: "dato5"
            }]
    }).data("kendoGrid");

}