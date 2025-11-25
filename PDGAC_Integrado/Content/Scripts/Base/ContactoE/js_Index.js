$(document).ready(function () {
    $(window).load(function () {

    });
    cargarGridContacto();


    $("#btnBuscarContacto").click(function(){
    cargarGridContacto();
    });


    $("#addModifyContacto").click(function () {


        var dataDetalleContacto = $("#gridContactos").data("kendoGrid");
        var itemDataContacto = dataDetalleContacto.dataItem(dataDetalleContacto.select());
        if (itemDataContacto != undefined) {


            var url = $(this).attr('data-url') + '?Contacto=' + itemDataContacto.XCONTACTO;
            console.log(url);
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
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

    $("#addEliminarContacto").click(function () {

        var dataDetalleContacto = $("#gridContactos").data("kendoGrid");
        var itemDataContacto = dataDetalleContacto.dataItem(dataDetalleContacto.select());
        if (itemDataContacto != undefined) {
            bootbox.confirm("¿Desea eliminar al contacto?", function (res) {
                if (res) {
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/Contacto/EliminaContacto',
                        type: 'POST',
                        data: JSON.stringify({ contacto: itemDataContacto.XCONTACTO }),
                        beforeSend: function () {
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                            } else {
                                bootbox.alert("El contacto se elimino correctamente!");
                                cargarGridContacto();
                            }
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });
                }
            });
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }

    });

});

function cargarGridContacto() {

    $("#gridContactos").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PersonaJuridica/ListarContactoE",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    filtro_Nombre: $('#txtfiltroNom').val(),
                    filtro_Apellidos: $('#txtfiltroApe').val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "L_GENM_CONTACTO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XCONTACTO: { type: "string" },
                    XPERSONA_NATURAL: { type: "string" },
                    XPERSONA_JURIDICA: { type: "string" },
                    NOMBRES: { type: "string" },
                    APELLIDOS: { type: "string" },
                    CORREO: { type: "string" },
                    CARGO_DESCRIPCION: { type: "string" },
                    DIRECCION: { type: "string" },
                    TELEFONO: { type: "string" },
                    TELEFONO_ADICIONAL: { type: "string" }
                    //FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridContactos").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XCONTACTO",
                title: "ID_CONTACTO",
                hidden: true
            }, {
                field: "XPERSONA_NATURAL",
                title: "ID_PERSONA_NATURAL",
                hidden: true
            }, {
                field: "XPERSONA_JURIDICA",
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "NOMBRES",
                title: "<div style='text-align:center;'><strong>NOMBRES</strong></div>",
                width: 200
            }, {
                field: "APELLIDOS",
                title: "<div style='text-align:center;'><strong>APELLIDOS</strong></div>",
                width: 200
            }, {
                field: "CARGO_DESCRIPCION",
                title: "<div style='text-align:center;'><strong>CARGO</strong></div>",
                width: 250
            }, {
                field: "DIRECCION",
                title: "<div style='text-align:center;'><strong>DIRECCION</strong></div>",
                width: 350
            }, {
                field: "CORREO",
                title: "<div style='text-align:center;'><strong>CORREO</strong></div>",
                width: 250
            }, {
                field: "TELEFONO",
                title: "<div style='text-align:center;'><strong>TELEFONO</strong></div>",
                width: 120
            }, {
                field: "TELEFONO_ADICIONAL",
                title: "<div style='text-align:center;'><strong>TELEFONO <br>ADICIONAL</strong></div>",
                width: 120
            }]
    }).data("kendoGrid");

}
