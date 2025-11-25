$(document).ready(function () {

    $("#txtAnio").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');

                var lObjeto = [];
                var multiselect = $("#txtNumero").data("kendoComboBox");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

            } else {
                
                if ($.trim($("#txtAnio").data("kendoComboBox").value()) != "" && $("#txtAnio").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetNumero',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Ano: $("#txtAnio").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var l_T_Genm_Numero = data.data;

                                var lObjeto = [];
                                $.each(l_T_Genm_Numero, function (index, value) {
                                    var oNumero = {
                                        value: value.ID_NOTAM,
                                        text: value.NUMERO_GENERADO
                                    }
                                    lObjeto.push(oNumero);
                                });


                                var multiselect = $("#txtNumero").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {

                    var lObjeto = [];
                    var multiselect = $("#txtNumero").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#txtNumero").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#txtTemporada").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#txtTemporada").data("kendoComboBox").value()) != "" && $("#txtTemporada").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetEmpresaDiscusion',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#txtTemporada").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var lista_Empresa = data.data;

                                var lObjeto = [];
                                var multiselect = $("#txtAeropuerto").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                var multiselect = $("#txtTipoOperacion").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                var multiselect = $("#txtNroVuelo").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Empresa, function (index, value) {
                                    var oEmpresa = {
                                        value: value.ID_PERSONA_JURIDICA,
                                        text: value.RAZON_SOCIAL
                                    }
                                    lObjeto.push(oEmpresa);
                                });


                                var multiselect = $("#txtAerolinea").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {

                    var lObjeto = [];
                    var multiselect = $("#txtAerolinea").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#txtAerolinea").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#txtAerolinea").data("kendoComboBox").value()) != "" && $("#txtAerolinea").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetAeropuertoDiscusion',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#txtTemporada").val(),
                            Id_Empresa: $("#txtAerolinea").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var lista_Aerodromo = data.data;

                                var lObjeto = [];
                                var multiselect = $("#txtTipoOperacion").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                var multiselect = $("#txtNroVuelo").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Aerodromo, function (index, value) {
                                    var oEmpresa = {
                                        value: value.ID_AERODROMO,
                                        text: value.IATA
                                    }
                                    lObjeto.push(oEmpresa);
                                });


                                var multiselect = $("#txtAeropuerto").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {

                    var lObjeto = [];
                    var multiselect = $("#txtAeropuerto").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#txtAeropuerto").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#txtAeropuerto").data("kendoComboBox").value()) != "" && $("#txtAeropuerto").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetTipoOperacionDiscusion',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#txtTemporada").val(),
                            Id_Empresa: $("#txtAerolinea").val(),
                            Id_Aerodromo_Origen: $("#txtAeropuerto").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var lista_Tipo_Operacion = data.data;

                                var lObjeto = [];
                                var multiselect = $("#txtNroVuelo").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);


                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Tipo_Operacion, function (index, value) {
                                    var oEmpresa = {
                                        value: value.ID_TIPO_OPERA_SLOT,
                                        text: value.ABREVIATURA
                                    }
                                    lObjeto.push(oEmpresa);
                                });


                                var multiselect = $("#txtTipoOperacion").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {

                    var lObjeto = [];
                    var multiselect = $("#txtTipoOperacion").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#txtTipoOperacion").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#txtTipoOperacion").data("kendoComboBox").value()) != "" && $("#txtTipoOperacion").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/DiscusionSlot/GetNroVueloDiscusion',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Temporada: $("#txtTemporada").val(),
                            Id_Empresa: $("#txtAerolinea").val(),
                            Id_Aerodromo_Origen: $("#txtAeropuerto").val(),
                            Id_Tipo_Operacion: $("#txtTipoOperacion").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var lista_Nro_Vuelo = data.data;

                                var lObjeto = [];
                                lObjeto.push({
                                    value: 0,
                                    text: ""
                                });
                                $.each(lista_Nro_Vuelo, function (index, value) {
                                    var oEmpresa = {
                                        value: value.NRO_VUELO,
                                        text: value.NRO_VUELO
                                    }
                                    lObjeto.push(oEmpresa);
                                });


                                var multiselect = $("#txtNroVuelo").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {

                }
            }
        }
    });

    $("#txtNroVuelo").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#txtSituacion").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    


    cargarGrid();

    $("#btnRegDiscusion").click(function () {

        modalAjaxRequestGet("/DiscusionSlot/addDiscusion", "", "", "");

    });
    
    $("#btnVerSuceso").click(function () {


        var dataDetalle = $("#grid").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/BandejaSucesoNO/IndexAdmin';

            var url = urlx + '?Index=' + itemDatadetalle.XID_SUCESO_NO + '&Tipo=' + itemDatadetalle.ID_TIPO_SUCESO_NO;
            
            

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });

    $("#btnBuscar").click(function () {        
        cargarGrid();
    });

    $("#btnExcelDiscusion").click(function () {

        var Id_Ano = $('#txtAnio').val();
        var Id_Numero = $('#txtNumero').val();
        var Id_Aerolinea = $('#txtAerolinea').val();
        var Id_Aeropuerto = $('#txtAeropuerto').val();
        var Id_Situacion = $('#txtSituacion').val();
        var Id_Tipo_Operacion = $('#txtTipoOperacion').val();
        var Id_Temporada = $('#txtTemporada').val();
        var Nro_Vuelo = $('#txtNroVuelo').val();

        var strRuta = "/DiscusionSlot/ExportarExcel?"

        strRuta += "Id_Ano=" + Id_Ano;
        strRuta += "&Id_Numero=" + Id_Numero;
        strRuta += "&Id_Aerolinea=" + Id_Aerolinea;
        strRuta += "&Id_Aeropuerto=" + Id_Aeropuerto;
        strRuta += "&Id_Situacion=" + Id_Situacion;
        strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
        strRuta += "&Id_Temporada=" + Id_Temporada;
        strRuta += "&Nro_Vuelo=" + Nro_Vuelo;

        window.open(strRuta);
    });

    $("#grid").on("click", ".k-grid-Ver", function (e) {
        e.preventDefault();


        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        console.log(dataItem.XID_DISCUSION_SLOT);       

        modalAjaxRequestGet("/DiscusionSlot/addDiscusion", "", "", 'Index=' + dataItem.XID_DISCUSION_SLOT);

    });

    $("#grid").on("click", ".k-grid-EliminarDiscusion", function (e) {
        e.preventDefault();


        var grid = $("#grid").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        bootbox.confirm("¿Desea eliminar la discusión <b>" + dataItem.NUM_GENERADO + "</b>?", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/DiscusionSlot/SaveBajaDiscusion',
                    type: 'POST',
                    data: JSON.stringify({ Index: dataItem.XID_DISCUSION_SLOT }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            cargarGrid();
                        }

                        desbloqObject();

                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });

            }
        });

    });

    $("#btnLimpiar").click(function () {
        window.location = "/DiscusionSlot/Index";
    });

});

function cargarGrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/DiscusionSlot/ListaDiscusion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Id_Ano: $('#txtAnio').val(),
                    Id_Numero: $('#txtNumero').val(),
                    Id_Aerolinea: $('#txtAerolinea').val(),
                    Id_Aeropuerto: $('#txtAeropuerto').val(),
                    Id_Situacion: $('#txtSituacion').val(),
                    Id_Tipo_Operacion: $('#txtTipoOperacion').val(),
                    Id_Temporada: $('#txtTemporada').val(),
                    Nro_Vuelo: $('#txtNroVuelo').val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_Lista",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_DISCUSION_SLOT: { type: "string" },
                    DESC_AEROPUERTO_OD: { type: "string" },
                    DESC_EMPRESA: { type: "string" },
                    DESC_DESTINO: { type: "string" },
                    DESC_TEMPORADA: { type: "string" },
                    DESC_SITUACION: { type: "string" },
                    DESC_TIPO_OPERACION: { type: "string" },
                    OCURRENCIA: { type: "string" },
                    NRO_VUELO: { type: "string" },
                    DESC_FECHA_INICIO_PROG: { type: "string" },
                    DESC_FECHA_FIN_PROG: { type: "string" },
                    DESC_FECHA_FIN_PLAZO: { type: "string" },
                    NUM_GENERADO: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#grid").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                    "<a class='btn btn-primary btn-xs k-grid-Ver' data-toggle='tooltip' data-placement='bottom' title='Editar Discusión'><span class='glyphicon glyphicon-eye-open'></span></a> " +
                    "<a class='btn btn-danger btn-xs k-grid-EliminarDiscusion' data-toggle='tooltip' data-placement='bottom' title='Eliminar Discusión'><span class='glyphicon glyphicon-trash'></span></a>" +
                    "</div>",
                width: 90
            },{
                field: "XID_DISCUSION_SLOT",
                title: "XID_DISCUSION_SLOT",
                hidden: true
            }, {
                field: "NUM_GENERADO",
                title: "CÓDIGO",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            }, {
                field: "OCURRENCIA",
                title: "OCURRENCIA",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            }, {
                field: "DESC_TEMPORADA",
                title: "TEMPORADA",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            }, {
                field: "DESC_EMPRESA",
                title: "AEROLÍNEA",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            }, {
                field: "DESC_AEROPUERTO_OD",
                title: "DESTINO",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            }, {
                field: "DESC_TIPO_OPERACION",
                title: "TIPO OPERACIÓN",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            }, {
                field: "NRO_VUELO",
                title: "NÚMERO VUELO",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            }, {
                field: "DESC_SITUACION",
                title: "SITUACIÓN",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            }, {
                title: "F. PROGRAMACIÓN",
                template: function (dataItem) {
                    return "<div style='text-align: center; line-height:1.5'>"
                        + (dataItem.DESC_FECHA_INICIO_PROG) + "<br/>"
                        + (dataItem.DESC_FECHA_FIN_PROG || "")
                        + "</div>";
                },
                flex: 1,
            }, {
                field: "DESC_FECHA_FIN_PLAZO",
                title: "FECHA PLAZO",
                flex: 1,
                attributes: {
                    style: "text-align: center;"
                }
            }]
    }).data("kendoGrid");

}
