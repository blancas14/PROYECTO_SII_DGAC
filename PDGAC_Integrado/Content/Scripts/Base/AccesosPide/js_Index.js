$(document).ready(function () {
    $(window).load(function () {

        $("#descripcion").focus();

        cargaGridAccesoPide();

        $("#btnBuscarUsuario").click(function () {
            cargaGridAccesoPide();

        });

        $("#btnLimpiarUsuario").click(function () {
            $("#descripcion").val('');
            $("#descripcion").focus();

            cargaGridAccesoPide();
        });



        $("#addNewUsuario").click(function () {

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

        $("#addDisabledUsuario").click(function () {

            var url = $(this).attr("data-url");
            var dataDetalleAcceso = $("#gridAccesos").data("kendoGrid");
            var itemDataAcceso = dataDetalleAcceso.dataItem(dataDetalleAcceso.select());
            if (itemDataAcceso != undefined) {

                bootbox.confirm("¿Estas seguro de inhabilitar al usuario " + itemDataAcceso.FULLNAME_PERSONA_NATURAL + " para realizar las consultas PIDE ?", function (result) {
                    if (result) {
                        $.ajax({
                            url: url,
                            data: {
                                XID_ACCESO_WWSS_SERVICE: itemDataAcceso.XID_ACCESO_WWSS_SERVICE
                            },
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                desbloqObject();
                                if (!data.rpta) {
                                    errorAddModelo("divErrorAcceso", "ulListaAcceso", data.errores);
                                } else {
                                    cargaGridAccesoPide();
                                }
                            }
                        });
                    }
                });

            }
            else {
                bootbox.alert("Seleccione un registro de la tabla");
            }


        });

        $("#gridAccesos").on("click", ".k-grid-RptModificar", function (e) {
            e.preventDefault();
            var grid = $("#gridAccesos").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

            var url = "/AccesosPide/NewUser?Index=" + dataItem.XID_ACCESO_WWSS_SERVICE;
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

function cargaGridAccesoPide() {

    $("#gridAccesos").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/AccesosPide/ListarAccesosPermiso",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objNombreUsuario: $('#descripcion').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_ACCESO_WWSS_SERVICE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_ACCESO_WWSS_SERVICE: { type: "string" },
                    XID_USUARIO: { type: "string" },
                    LOGIN: { type: "string" },
                    FULLNAME_PERSONA_NATURAL: { type: "string" },
                    FEC_REG: { type: "date" },
                    FLG_ACTIVO: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridAccesos").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_ACCESO_WWSS_SERVICE",
                title: "XID_ACCESO_WWSS_SERVICE",
                hidden: true
            }, {
                field: "XID_USUARIO",
                title: "XID_USUARIO",
                hidden: true
            }, {
                field: "LOGIN",
                title: "LOGIN",
                width: 80
            }, {
                field: "FULLNAME_PERSONA_NATURAL",
                title: "COLABORADOR DGAC",
                width: 250
            }, {
                field: "FEC_REG",
                title: "F. ASIGNACIÓN",
                width: 120,
                format: "{0:dd-MM-yyyy HH:mm }"
            }, {
                field: "FLG_ACTIVO",
                title: "ACTIVO",
                template: "# if (FLG_ACTIVO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },{
                field: "FLG_ACTIVO",
                title: "ACCIONES",
                template: "<div align=center> " +
                          "# if (FLG_ESTADO == true) {# <a class='btn btn-primary btn-xs k-grid-RptModificar' data-toggle='tooltip' data-placement='bottom' title='Modificar Accesos'><span class='glyphicon glyphicon-edit'></span></a># }# " +
                          "</div>",
                width: 70
            }
            ]
    }).data("kendoGrid");

}