$(document).ready(function () {

    cargarGridContacto();


    $("#btnBuscarContacto").click(function () {
        cargarGridContacto();
    });

});


function cargarGridContacto() {

    $("#gridContactosCertificacion").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Contacto/ListaContactoCertificacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Persona_juridica: $('#XPERSONAJURIDICA').val(),
                    Id_Certificacion: $('#XCERTIFICACION').val(),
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
                    XCONTACTO_CERTIFICACION: { type: "string" },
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
        pageSize: 5,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridContactosCertificacion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XCONTACTO_CERTIFICACION",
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
                title: "NOMBRES",
                flex: 1
            }, {
                field: "APELLIDOS",
                title: "APELLIDOS",
                flex: 1
            }, {
                field: "CARGO_DESCRIPCION",
                title: "CARGO",
                flex: 1
            }, {
                field: "DIRECCION",
                title: "DIRECCION",
                flex: 1
            }, {
                field: "CORREO",
                title: "CORREO",
                flex: 1
            }, {
                field: "TELEFONO",
                title: "TELEFONO",
                flex: 1
            }, {
                field: "TELEFONO_ADICIONAL",
                title: "TELEFONO ADICIONAL",
                flex: 1
            }]
    }).data("kendoGrid");

}