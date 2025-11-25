$(document).ready(function () {
    $(window).load(function () {

        cargarGridContacto();
        cargarGridAutorizacion();
        cargarGridCertificacion();

        $("#addNewHistoricos").click(function () {

            var dataDetalleAuto= $("#gridAutorizacion").data("kendoGrid");
            var itemDataauto = dataDetalleAuto.dataItem(dataDetalleAuto.select());
            if (itemDataauto != undefined) {

                var url = $(this).attr('data-url') + '&XAUTORIZACION=' + itemDataauto.XAUTORIZACION;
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





    });

    $("#btnBuscarContacto").click(function () {
        cargarGridContacto();
    });

    $("#addModifyAutorizacion").click(function () {

        var dataDetalleAutorizacion = $("#gridAutorizacion").data("kendoGrid");
        var itemDataAutorizacion = dataDetalleAutorizacion.dataItem(dataDetalleAutorizacion.select());
        if (itemDataAutorizacion != undefined) {
            $("#addModifyAutorizacion").data("url", "/Autorizacion/Autorizacion?Autorizacion=" + itemDataAutorizacion.XAUTORIZACION +  "&Id_Persona_juridica=" + $("#XPERSONAJURIDICA").val() + "&tipo_empresa=" + $("#XNACIONALIDAD_").val() + "&tipo_usuario=" + $("#XTIPO_USUARIO_").val());
            $(location).attr("href", $(this).data('url'));
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


        
    });


    $("#addModifyCertificacion").click(function () {

        var dataDetalleCertificacion = $("#gridCertificacion").data("kendoGrid");
        var itemDataCertificacion = dataDetalleCertificacion.dataItem(dataDetalleCertificacion.select());
        if (itemDataCertificacion != undefined) {
            $("#addModifyCertificacion").data("url", "/Certificacion/Certificacion?Certificacion=" + itemDataCertificacion.XCERTIFICACION + "&Id_Persona_juridica=" + $("#XPERSONAJURIDICA").val() +  "&tipo_usuario=" + $("#XTIPO_USUARIO_").val());
            $(location).attr("href", $(this).data('url'));
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }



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



    $("#addEliminarAutorizacion").click(function () {

        var dataDetalleAutorizacion = $("#gridAutorizacion").data("kendoGrid");
        var itemDataAutorizacion = dataDetalleAutorizacion.dataItem(dataDetalleAutorizacion.select());
        if (itemDataAutorizacion != undefined) {
            bootbox.confirm("¿Desea eliminar la autorización?", function (res) {
                if (res) {
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/Autorizacion/EliminaAutorizacion',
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

    $("#addEliminarCertificacion").click(function () {

        var dataDetalleCertificacion = $("#gridCertificacion").data("kendoGrid");
        var itemDataCertificacion = dataDetalleCertificacion.dataItem(dataDetalleCertificacion.select());
        if (itemDataCertificacion != undefined) {
            bootbox.confirm("¿Desea eliminar la certificación?", function (res) {
                if (res) {
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/Certificacion/EliminaCertificacion',
                        type: 'POST',
                        data: JSON.stringify({ Certificacion: itemDataCertificacion.XCERTIFICACION }),
                        beforeSend: function () {
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                            } else {
                                bootbox.alert("La Certificación se elimino correctamente!");
                                cargarGridCertificacion();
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
                url: "/PersonaJuridica/ListarContacto",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    IDPERSONAJURIDICA: $('#XPERSONAJURIDICA').val(),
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
        pageSize: 5,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridContactos").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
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
                    NOMBRE_BASE_PRINCIPAL: { type: "string" },
                    SITUACION: { type: "string" }
                    //FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        //serverPaging: false,
        //serverFiltering: true,
        //serverSorting: true
    });

    var grid = $("#gridAutorizacion").kendoGrid({

        dataSource: dataSource,
        //scrollable: true,
        //resizable: true,
        pageable: {
            refresh: true,
            pageSizes: true,
            buttonCount: 3
        },
        filterable: {
            mode: "row"
        },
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
            },{
                field: "TIPO_AUTORIZACION_ORIGEN",
                title: "TIPO AUTORIZACION",
                flex: 1,
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                },
                template: "# if(ID_TIPO_AUTORIZACION_ORIGEN == 3){# <span class='divPV'>#=TIPO_AUTORIZACION_ORIGEN#</span> #} " +
                        "else if (ID_TIPO_AUTORIZACION_ORIGEN == 1){# <span class='divPO'>#=TIPO_AUTORIZACION_ORIGEN#  </span> #} " +
                        "else if (ID_TIPO_AUTORIZACION_ORIGEN == 2){# <span class='divAut'>#=TIPO_AUTORIZACION_ORIGEN#  </span> #} " +
                        "else {# <span>#=TIPO_AUTORIZACION_ORIGEN#  </span>  #}#"
            },{
                field: "TIPO_AUTORIZACION",
                title: "AUTORIZACION",
                flex: 1,
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                },
                template: "# if(ID_TIPO_AUTORIZACION_ORIGEN == 3){# <span class='divPV'>#=TIPO_AUTORIZACION#</span> #} " +
                        "else if (ID_TIPO_AUTORIZACION_ORIGEN == 1){# <span class='divPO'>#=TIPO_AUTORIZACION#  </span> #} " +
                        "else if (ID_TIPO_AUTORIZACION_ORIGEN == 2){# <span class='divAut'>#=TIPO_AUTORIZACION#  </span> #} " +
                        "else {# <span>#=TIPO_AUTORIZACION#  </span>  #}#"
            }, {
                field: "TIPO_ESTADO",
                title: "ESTADO",
                flex: 1,
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                },
                template: "# if(ID_TIPO_AUTORIZACION_ORIGEN == 3){# <span class='divPV'>#=TIPO_ESTADO#</span> #} " +
                        "else if (ID_TIPO_AUTORIZACION_ORIGEN == 1){# <span class='divPO'>#=TIPO_ESTADO#  </span> #} " +
                        "else if (ID_TIPO_AUTORIZACION_ORIGEN == 2){# <span class='divAut'>#=TIPO_ESTADO#  </span> #} " +
                        "else {# <span>#=TIPO_ESTADO#  </span>  #}#"
            }, {
                field: "RESOLUCION_DIRECTORIAL",
                title: "RESOLUCION DIRECTORIAL  /  <br> Nro. PVI o PVN",
                flex: 1,
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                },
                template: "# if(ID_TIPO_AUTORIZACION_ORIGEN == 3){# <span class='divPV'>#=RESOLUCION_DIRECTORIAL#</span> #} " +
                        "else if (ID_TIPO_AUTORIZACION_ORIGEN == 1){# <span class='divPO'>#=RESOLUCION_DIRECTORIAL#  </span> #} " +
                        "else if (ID_TIPO_AUTORIZACION_ORIGEN == 2){# <span class='divAut'>#=RESOLUCION_DIRECTORIAL#  </span> #} " +
                        "else {# <span>#=RESOLUCION_DIRECTORIAL#  </span>  #}#"
            }, {
                field: "NOMBRE_BASE_PRINCIPAL",
                title: "NOMBRE BASE",
                flex: 1,
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            }, {
                field: "SITUACION",
                title: "SITUACION",
                flex: 1,
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            }]
    }).data("kendoGrid");

}

function cargarGridCertificacion() {

    $("#gridCertificacion").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PersonaJuridica/ListarCertificacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    IDPERSONAJURIDICA: $('#XPERSONAJURIDICA').val(),
                    tipo_usuario: $('#XTIPO_USUARIO_').val()
                    //page: options.page,
                    //pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "L_GENM_CERTIFICACION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XCERTIFICACION: { type: "string" },
                    XPERSONA_JURIDICA: { type: "string" },
                    TIPO_GIRO: { type: "string" },
                    TIPO_ESTADO_CERT: { type: "string" },
                    NRO_CERTIFICADO: { type: "string" },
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

    var grid = $("#gridCertificacion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        //pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XCERTIFICACION",
                title: "ID_CERTIFICACION",
                hidden: true
            }, {
                field: "XPERSONA_JURIDICA",
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "TIPO_GIRO",
                title: "TIPO GIRO",
                flex: 1
            }, {
                field: "TIPO_ESTADO_CERT",
                title: "ESTADO",
                flex: 1
            }, {
                field: "NRO_CERTIFICADO",
                title: "NRO. CERTIFICADO",
                flex: 1
            },  {
                field: "NOMBRE_BASE_PRINCIPAL",
                title: "NOMBRE BASE",
                flex: 1
            }]
    }).data("kendoGrid");

}