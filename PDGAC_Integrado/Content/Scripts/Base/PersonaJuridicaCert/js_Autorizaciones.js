$(document).ready(function () {
    $(window).load(function () {

        cargarGridAutorizacion();

        $("#txtFechaInicio").css("width", "100%").kendoDatePicker();
        $("#txtFechaCaducidad").css("width", "100%").kendoDatePicker();


        $("#BtnAddNewAutorizacion").click(function () {

            var url = $(this).attr('data-url') + '&Id_Persona_juridica=' + $("#XPERSONAJURIDICA").val();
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


        $("#addModifyAutorizacion").click(function () {


            var dataDetalleAutorizacion = $("#gridAutorizacion").data("kendoGrid");
            var itemDataAutorizacion = dataDetalleAutorizacion.dataItem(dataDetalleAutorizacion.select());
            if (itemDataAutorizacion != undefined) {

                var url = $(this).attr('data-url') + '&Id_Persona_juridica=' + $("#XPERSONAJURIDICA").val() + '&Autorizacion=' + itemDataAutorizacion.XAUTORIZACION;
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
                bootbox.alert("Seleccione una Autorizacion");
            }


        });


        $("#addEliminarAutorizacion").click(function () {

            var dataDetalleAutorizacion = $("#gridAutorizacion").data("kendoGrid");
            var itemDataAutorizacion = dataDetalleAutorizacion.dataItem(dataDetalleAutorizacion.select());
            if (itemDataAutorizacion != undefined) {
                bootbox.confirm("¿Desea eliminar la autorización?", function (res) {
                    if (res) {
                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/Autorizaciones/EliminaAutorizacion',
                            type: 'POST',
                            data: JSON.stringify({ Autorizacion: itemDataAutorizacion.XAUTORIZACION }),
                            beforeSend: function () {
                            },
                            success: function (data) {
                                console.log(data);
                                if (!data.rpta) {
                                } else {
                                    bootbox.alert("La Autorización se elimino correctamente!");
                                    cargarGridAutorizacion();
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
});


function cargarGridAutorizacion() {

    $("#gridAutorizacion").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PersonaJuridica/ListarAutorizacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    IDPERSONAJURIDICA: $('#XPERSONAJURIDICA').val(),
                    tipo_empresa: $('#XNACIONALIDAD_').val(),
                    tipo_usuario: $('#XTIPO_USUARIO_').val()
                    //page: options.page,
                    //pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "L_GENM_AUTORIZACION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XAUTORIZACION: { type: "string" },
                    XPERSONA_JURIDICA: { type: "string" },
                    TIPO_AUTORIZACION: { type: "string" },
                    TIPO_AUTORIZACION_ORIGEN: { type: "string" },
                    TIPO_ESTADO: { type: "string" },
                    RESOLUCION_DIRECTORIAL: { type: "string" },
                    NOMBRE_BASE_PRINCIPAL: { type: "string" }
                    //FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        //pageSize: 5,
        //serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridAutorizacion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        //pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XAUTORIZACION",
                title: "ID_AUTORIZACION",
                hidden: true
            }, {
                field: "XPERSONA_JURIDICA",
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "TIPO_AUTORIZACION_ORIGEN",
                title: "TIPO AUTORIZACION",
                flex: 1
            },{
                field: "TIPO_AUTORIZACION",
                title: "AUTORIZACION",
                flex: 1
            },  {
                field: "TIPO_ESTADO",
                title: "ESTADO",
                flex: 1
            }, {
                field: "RESOLUCION_DIRECTORIAL",
                title: "RESOLUCION DIRECTORIAL  /  <br> Nro. PVI o PVN",
                flex: 1
            }, {
                field: "NOMBRE_BASE_PRINCIPAL",
                title: "NOMBRE BASE",
                flex: 1
            }]
    }).data("kendoGrid");

}