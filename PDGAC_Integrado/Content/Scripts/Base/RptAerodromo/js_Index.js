$(document).ready(function () {

    CargarReporte();
    console.log('e');

    

});

function CargarReporte() {
    var datasource = new kendo.data.HierarchicalDataSource({
        transport: {
            read: {
                url: "/RptAerodromo/ListarReporte",
                dataType: 'json',
                cache: false
            }
        },
        schema: {
            model: {
                id: 'id',
                hasChildren: 'hasChildren',
                children: 'items',
                fields: {
                    text: 'text',
                }
            }
        }
    });

    var treeview = $("#treeview").kendoTreeView({
        dataSource: datasource,
        select: function (e) {
            var id = $("#treeview").getKendoTreeView().dataItem(e.node).id;
            crearReporte(id);

        },
        messages: {
            loading: "Cargando..."
        }
    });

}


function crearReporte(id) {

    //$('#XID_AULA').val(id)
    console.log(id);

    $.ajax({
        type: 'GET',
        url: '/RptAerodromo/Reporte?Index=' + id,
        datatype: "html",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#divReporte').html(data);
            CargarFiltros();

            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });


}

function CargarFiltros() {

    
    $("#l_ID_TIPO_AMBITO_RPT1").css("width", "100%").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            if ($("#l_ID_TIPO_AMBITO_RPT1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
            
            if ($.trim($("#l_ID_TIPO_AMBITO_RPT1").data("kendoMultiSelect").value()) != "" && $("#l_ID_TIPO_AMBITO_RPT1").data("kendoMultiSelect").value() != null)
            {

                $("#divRpt1").hide();

                $.ajax({
                    datatype: 'json',
                    url: '/RptAerodromo/GetAnio',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Tipo_Ambito: $.trim($("#l_ID_TIPO_AMBITO_RPT1").data("kendoMultiSelect").value().join()),
                        Id_Flg: 2
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_Ano = data.l_Ano;
                            var cant = l_Ano.length;

                            var lObjeto = [];
                            var multiselect = $("#l_Ano_Id_RPT1").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);
                            
                            $("#ID_RUTA_RPT1").data("kendoComboBox").value("");

                            var lObjetoCiudad = [];
                            var multiselect = $("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiudad);
                            multiselect.value([]);


                            if (cant > 0) {
                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_Ano, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_ANO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_Ano_Id_RPT1").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }


                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });

            } else {
                var lObjeto = [];
                var multiselect = $("#l_Ano_Id_RPT1").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

                $("#ID_RUTA_RPT1").data("kendoComboBox").value("");

                var lObjetoCiudad = [];
                var multiselect = $("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoCiudad);
                multiselect.value([]);

            }

            
        }
    });

    $("#l_Ano_Id_RPT1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($("#l_Ano_Id_RPT1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            $("#divRpt1").hide();

            if ($.trim($("#l_Ano_Id_RPT1").data("kendoMultiSelect").value()) != "" && $("#l_Ano_Id_RPT1").data("kendoMultiSelect").value() != null) {

                $("#ID_RUTA_RPT1").data("kendoComboBox").value("");

                var lObjeto = [];
                var multiselect = $("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

            } else {

                $("#ID_RUTA_RPT1").data("kendoComboBox").value("");

                var lObjeto = [];
                var multiselect = $("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);
                
            }
        }
    });
    

    $("#ID_RUTA_RPT1").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_RUTA_RPT1").data("kendoComboBox").value()) != "" && $("#ID_RUTA_RPT1").data("kendoComboBox").value() != null) {
                    
                    $("#divRpt1").hide();

                    $.ajax({
                        datatype: 'json',
                        url: '/RptAerodromo/GetAllCiudad',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Ambito: $.trim($("#l_ID_TIPO_AMBITO_RPT1").data("kendoMultiSelect").value().join()),
                            Id_Ano: $.trim($("#l_Ano_Id_RPT1").data("kendoMultiSelect").value().join()),
                            Id_Origen: $.trim($("#ID_RUTA_RPT1").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                var l_Ciudad = data.l_Ciudad;
                                var cant = l_Ciudad.length;
                                var lObjeto = [];
                                var multiselect = $("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                if (cant > 0) {
                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_Ciudad, function (index, value) {
                                        var Objeto = {
                                            value: value.CIUDAD,
                                            text: value.CIUDAD
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                }

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjeto = [];
                    var multiselect = $("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#l_ID_CIUDAD_RPT1").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
            $("#divRpt1").hide();
        }
    });


    ////RPT2
    $("#ID_TIPO_AMBITO_RPT2").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

               
                if ($.trim($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value()) != "" && $("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value() != null) {

                    if ($.trim($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value()) == 1) {
                        $("#divNacional").show();
                        $("#divInternacional").hide();
                    }
                    else {
                        $("#divInternacional").show();
                        $("#divNacional").hide();
                    }

                    $("#divRpt1").hide();

                    $.ajax({
                        datatype: 'json',
                        url: '/RptAerodromo/GetAnio',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Tipo_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value()),
                            Id_Flg: 1
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                var l_Ano = data.l_Ano;
                                var cant = l_Ano.length;

                                var lObjeto = [];
                                var multiselect = $("#l_Ano_Id_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjetoTO = [];
                                var multiselect = $("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoTO);
                                multiselect.value([]);

                                $("#ID_RUTA_RPT2").data("kendoComboBox").value("");

                                var lObjetoCiudad = [];
                                var multiselect = $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoCiudad);
                                multiselect.value([]);

                                var lObjetoContinente = [];
                                var multiselect = $("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoContinente);
                                multiselect.value([]);

                                var lObjetoPais = [];
                                var multiselect = $("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoPais);
                                multiselect.value([]);

                                $("#ID_RUTA_INT_RPT2").data("kendoComboBox").value("");

                                var lObjetoCiudadInt = [];
                                var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoCiudadInt);
                                multiselect.value([]);

                                if (cant > 0) {
                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_Ano, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_ANO,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#l_Ano_Id_RPT2").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                }
                                

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjeto = [];
                    var multiselect = $("#l_Ano_Id_RPT2").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);

                    var lObjetoTO = [];
                    var multiselect = $("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoTO);
                    multiselect.value([]);

                    $("#ID_RUTA_RPT2").data("kendoComboBox").value("");

                    var lObjetoCiudad = [];
                    var multiselect = $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoCiudad);
                    multiselect.value([]);

                    var lObjetoContinente = [];
                    var multiselect = $("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoContinente);
                    multiselect.value([]);

                    var lObjetoPais = [];
                    var multiselect = $("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoPais);
                    multiselect.value([]);

                    $("#ID_RUTA_INT_RPT2").data("kendoComboBox").value("");

                    var lObjetoCiudadInt = [];
                    var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoCiudadInt);
                    multiselect.value([]);

                }

            }
        }
    });

    $("#l_Ano_Id_RPT2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value()) != "" && $("#l_Ano_Id_RPT2").data("kendoMultiSelect").value() != null) {

                $("#divRpt1").hide();

                $.ajax({
                    datatype: 'json',
                    url: '/RptAerodromo/GetTipoOperacion',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Ano: $.trim($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value().join()),
                        Id_Tipo_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_Tipo_Operacion = data.l_T_MAE_FORMATO_OPERACION;

                            var lObjeto = [];
                            var multiselect = $("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);

                            $("#ID_RUTA_RPT2").data("kendoComboBox").value("");

                            var lObjetoDepart = [];
                            var multiselect = $("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoDepart);
                            multiselect.value([]);

                            var lObjetoCiudad = [];
                            var multiselect = $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiudad);
                            multiselect.value([]);

                            var lObjetoContinente = [];
                            var multiselect = $("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoContinente);
                            multiselect.value([]);

                            var lObjetoPais = [];
                            var multiselect = $("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoPais);
                            multiselect.value([]);

                            $("#ID_RUTA_INT_RPT2").data("kendoComboBox").value("");

                            var lObjetoCiudadInt = [];
                            var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiudadInt);
                            multiselect.value([]);

                            lObjeto.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_Tipo_Operacion, function (index, value) {
                                var Objeto = {
                                    value: value.ID_FORMATO_OPERACION,
                                    text: value.DESCRIPCION
                                }
                                lObjeto.push(Objeto);
                            });
                            var multiselect = $("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect");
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
                var multiselect = $("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

                $("#ID_RUTA_RPT2").data("kendoComboBox").value("");

                var lObjetoDepart = [];
                var multiselect = $("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoDepart);
                multiselect.value([]);

                var lObjetoCiudad = [];
                var multiselect = $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoCiudad);
                multiselect.value([]);

                var lObjetoContinente = [];
                var multiselect = $("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoContinente);
                multiselect.value([]);

                var lObjetoPais = [];
                var multiselect = $("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoPais);
                multiselect.value([]);

                $("#ID_RUTA_INT_RPT2").data("kendoComboBox").value("");

                var lObjetoCiudadInt = [];
                var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoCiudadInt);
                multiselect.value([]);
            }
        }
    });
    
    $("#l_ID_FORMATO_OPERACION_RPT2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value()) != "" && $("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value() != null) {

                $("#divRpt1").hide();

                $.ajax({
                    datatype: 'json',
                    url: '/RptAerodromo/GetContinente',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Ano: $.trim($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value().join()),
                        Id_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value()),
                        Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_Continente = data.l_Continente;
                            var cant = l_Continente.length;

                            $("#ID_RUTA_RPT2").data("kendoComboBox").value("");

                            var lObjetoDepart = [];
                            var multiselect = $("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoDepart);
                            multiselect.value([]);

                            var lObjetoCiudad = [];
                            var multiselect = $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiudad);
                            multiselect.value([]);

                            var lObjeto = [];
                            var multiselect = $("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);
                            
                            var lObjetoPais = [];
                            var multiselect = $("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoPais);
                            multiselect.value([]);

                            $("#ID_RUTA_INT_RPT2").data("kendoComboBox").value("");

                            var lObjetoCiudadInt = [];
                            var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiudadInt);
                            multiselect.value([]);

                            if (cant > 0) {

                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_Continente, function (index, value) {
                                    var Objeto = {
                                        value: value.CONTINENTE,
                                        text: value.CONTINENTE
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                            }
                            

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {
                $("#ID_RUTA_RPT2").data("kendoComboBox").value("");

                var lObjetoDepart = [];
                var multiselect = $("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoDepart);
                multiselect.value([]);

                var lObjetoCiudad = [];
                var multiselect = $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoCiudad);
                multiselect.value([]);

                var lObjeto = [];
                var multiselect = $("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

                var lObjetoPais = [];
                var multiselect = $("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoPais);
                multiselect.value([]);

                $("#ID_RUTA_INT_RPT2").data("kendoComboBox").value("");

                var lObjetoCiudadInt = [];
                var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoCiudadInt);
                multiselect.value([]);

            }

        }
    });

    $("#ID_RUTA_RPT2").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_RUTA_RPT2").data("kendoComboBox").value()) != "" && $("#ID_RUTA_RPT2").data("kendoComboBox").value() != null) {
                    
                    $("#divRpt1").hide();

                    $.ajax({
                        datatype: 'json',
                        url: '/RptAerodromo/GetDepartamentoNacional',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Ano: $.trim($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value().join()),
                            Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value()),
                            Id_Ruta: $.trim($("#ID_RUTA_RPT2").data("kendoComboBox").value()),
                            Id_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                var l_Departamento = data.l_Departamento;
                                var cant = l_Departamento.length;

                                var lObjeto = [];
                                var multiselect = $("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjetoCiu = [];
                                var multiselect = $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoCiu);
                                multiselect.value([]);
                                
                                if (cant > 0) {

                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_Departamento, function (index, value) {
                                        var Objeto = {
                                            value: value.DEPARTAMENTO,
                                            text: value.DEPARTAMENTO
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);

                                }
                                

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjeto = [];
                    var multiselect = $("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);

                    var lObjetoCiu = [];
                    var multiselect = $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoCiu);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#l_ID_DEPARTAMENTO_RPT2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect").value()) != "" && $("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect").value() != null) {

                $("#divRpt1").hide();

                $.ajax({
                    datatype: 'json',
                    url: '/RptAerodromo/GetCiudadNacional',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Ano: $.trim($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value().join()),
                        Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value().join()),
                        Id_Ruta: $.trim($("#ID_RUTA_RPT2").data("kendoComboBox").value()),
                        Id_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value()),
                        Id_Departamento: $.trim($("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect").value().join())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_Ciudad = data.l_Ciudad;
                            var cant = l_Ciudad.length;

                            var lObjeto = [];
                            var multiselect = $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);

                            if (cant > 0) {

                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_Ciudad, function (index, value) {
                                    var Objeto = {
                                        value: value.CIUDAD,
                                        text: value.CIUDAD
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                            }
                            

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });

            } else {
                var lObjeto = [];
                var multiselect = $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

            }

        }
    });

    $("#l_ID_CIUDAD_RPT2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            $("#divRpt1").hide();

            if ($("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }


        }
    });

    $("#l_ID_CONTINENTE_RPT2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect").value()) != "" && $("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect").value() != null) {

                $("#divRpt1").hide();

                $.ajax({
                    datatype: 'json',
                    url: '/RptAerodromo/GetPais',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Ano: $.trim($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value().join()),
                        Id_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value()),
                        Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value()),
                        Id_Continente: $.trim($("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect").value().join()),
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_Pais = data.l_Pais;
                            var cant = l_Pais.length;

                            var lObjeto = [];
                            var multiselect = $("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);
                            
                            $("#ID_RUTA_INT_RPT2").data("kendoComboBox").value("");

                            var lObjetoCiudadInt = [];
                            var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiudadInt);
                            multiselect.value([]);

                            if (cant > 0) {
                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_Pais, function (index, value) {
                                    var Objeto = {
                                        value: value.PAIS,
                                        text: value.PAIS
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjeto = [];
                var multiselect = $("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

                $("#ID_RUTA_INT_RPT2").data("kendoComboBox").value("");

                var lObjetoCiudadInt = [];
                var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoCiudadInt);
                multiselect.value([]);

            }

        }
    });

    $("#l_ID_PAIS_INT_RPT2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            $("#divRpt1").hide();

            $("#ID_RUTA_INT_RPT2").data("kendoComboBox").value("");

            var lObjetoCiudadInt = [];
            var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
            multiselect.setDataSource(lObjetoCiudadInt);
            multiselect.value([]);
        }
    });

    $("#ID_RUTA_INT_RPT2").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_RUTA_INT_RPT2").data("kendoComboBox").value()) != "" && $("#ID_RUTA_INT_RPT2").data("kendoComboBox").value() != null) {

                    $("#divRpt1").hide();

                    $.ajax({
                        datatype: 'json',
                        url: '/RptAerodromo/GetCiudadInternacional',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Ano: $.trim($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value().join()),
                            Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value()),
                            Id_Continente: $.trim($("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect").value()),
                            Id_Pais: $.trim($("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect").value()),
                            Id_Ruta: $.trim($("#ID_RUTA_INT_RPT2").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                var l_Ciudad = data.l_Ciudad;
                                var cant = l_Ciudad.length;

                                var lObjeto = [];
                                var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                if (cant > 0) {
                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_Ciudad, function (index, value) {
                                        var Objeto = {
                                            value: value.DESCRIPCION,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                }
                                

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjeto = [];
                    var multiselect = $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#l_ID_CIUDAD_INT_RPT2").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#divRpt1").hide();

            if ($("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });

    //////RPT3
    
    $("#ID_TIPO_AMBITO_RPT3").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {

                if ($.trim($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value()) != "" && $("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value() != null) {

                    if ($.trim($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value()) == 1) {
                        $("#divNacional").show();
                        $("#divInternacional").hide();
                    }
                    else {
                        $("#divInternacional").show();
                        $("#divNacional").hide();
                    }

                    $("#divRpt1").hide();

                    $.ajax({
                        datatype: 'json',
                        url: '/RptAerodromo/GetAnio',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Tipo_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value()),
                            Id_Flg: 1
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                var l_Ano = data.l_Ano;
                                var cant = l_Ano.length;

                                var lObjeto = [];
                                var multiselect = $("#l_Ano_Id_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjetoTO = [];
                                var multiselect = $("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoTO);
                                multiselect.value([]);

                                $("#ID_RUTA_RPT3").data("kendoComboBox").value("");

                                var lObjetoDepart = [];
                                var multiselect = $("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoDepart);
                                multiselect.value([]);

                                var lObjetoCiudad = [];
                                var multiselect = $("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoCiudad);
                                multiselect.value([]);

                                var lObjetoContinente = [];
                                var multiselect = $("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoContinente);
                                multiselect.value([]);

                                var lObjetoPais = [];
                                var multiselect = $("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoPais);
                                multiselect.value([]);

                                $("#ID_RUTA_INT_RPT3").data("kendoComboBox").value("");

                                var lObjetoCiudadInt = [];
                                var multiselect = $("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoCiudadInt);
                                multiselect.value([]);

                                if (cant > 0) {
                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_Ano, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_ANO,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#l_Ano_Id_RPT3").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                }


                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjeto = [];
                    var multiselect = $("#l_Ano_Id_RPT3").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);

                    var lObjetoTO = [];
                    var multiselect = $("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoTO);
                    multiselect.value([]);

                    $("#ID_RUTA_RPT3").data("kendoComboBox").value("");

                    var lObjetoDepart = [];
                    var multiselect = $("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoDepart);
                    multiselect.value([]);

                    var lObjetoCiudad = [];
                    var multiselect = $("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoCiudad);
                    multiselect.value([]);

                    var lObjetoContinente = [];
                    var multiselect = $("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoContinente);
                    multiselect.value([]);

                    var lObjetoPais = [];
                    var multiselect = $("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoPais);
                    multiselect.value([]);

                    $("#ID_RUTA_INT_RPT3").data("kendoComboBox").value("");

                    var lObjetoCiudadInt = [];
                    var multiselect = $("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoCiudadInt);
                    multiselect.value([]);
                }

            }
        }
    });

    $("#l_Ano_Id_RPT3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            if ($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }


            if ($.trim($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value()) != "" && $("#l_Ano_Id_RPT3").data("kendoMultiSelect").value() != null) {

                $("#divRpt1").hide();

                $.ajax({
                    datatype: 'json',
                    url: '/RptAerodromo/GetTipoOperacion',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Ano: $.trim($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value().join()),
                        Id_Tipo_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_Tipo_Operacion = data.l_T_MAE_FORMATO_OPERACION;

                            var lObjeto = [];
                            var multiselect = $("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);
                            
                            $("#ID_RUTA_RPT3").data("kendoComboBox").value("");

                            var lObjetoDepart = [];
                            var multiselect = $("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoDepart);
                            multiselect.value([]);

                            var lObjetoCiudad = [];
                            var multiselect = $("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiudad);
                            multiselect.value([]);

                            var lObjetoContinente = [];
                            var multiselect = $("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoContinente);
                            multiselect.value([]);

                            var lObjetoPais = [];
                            var multiselect = $("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoPais);
                            multiselect.value([]);

                            $("#ID_RUTA_INT_RPT3").data("kendoComboBox").value("");

                            var lObjetoCiudadInt = [];
                            var multiselect = $("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiudadInt);
                            multiselect.value([]);

                            lObjeto.push({
                                value: 0,
                                text: "TODOS"
                            });
                            $.each(l_Tipo_Operacion, function (index, value) {
                                var Objeto = {
                                    value: value.ID_FORMATO_OPERACION,
                                    text: value.DESCRIPCION
                                }
                                lObjeto.push(Objeto);
                            });
                            var multiselect = $("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect");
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
                var multiselect = $("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

                $("#ID_RUTA_RPT3").data("kendoComboBox").value("");

                var lObjetoDepart = [];
                var multiselect = $("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoDepart);
                multiselect.value([]);

                var lObjetoCiudad = [];
                var multiselect = $("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoCiudad);
                multiselect.value([]);

                var lObjetoContinente = [];
                var multiselect = $("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoContinente);
                multiselect.value([]);

                var lObjetoPais = [];
                var multiselect = $("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoPais);
                multiselect.value([]);

                $("#ID_RUTA_INT_RPT3").data("kendoComboBox").value("");

                var lObjetoCiudadInt = [];
                var multiselect = $("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoCiudadInt);
                multiselect.value([]);
            }

        }
    });

    
    $("#l_ID_FORMATO_OPERACION_RPT3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value()) != "" && $("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value() != null)
            {
                $("#divRpt1").hide();

                $.ajax({
                    datatype: 'json',
                    url: '/RptAerodromo/GetContinente',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Ano: $.trim($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value().join()),
                        Id_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value()),
                        Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value())                        
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_Continente = data.l_Continente;
                            var cant = l_Continente.length;
                            
                            $("#ID_RUTA_RPT3").data("kendoComboBox").value("");

                            var lObjetoDepart = [];
                            var multiselect = $("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoDepart);
                            multiselect.value([]);

                            var lObjetoCiudad = [];
                            var multiselect = $("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiudad);
                            multiselect.value([]);

                            var lObjeto = [];
                            var multiselect = $("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);

                            var lObjetoPais = [];
                            var multiselect = $("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoPais);
                            multiselect.value([]);

                            $("#ID_RUTA_INT_RPT3").data("kendoComboBox").value("");

                            var lObjetoCiudadInt = [];
                            var multiselect = $("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiudadInt);
                            multiselect.value([]);

                            if (cant > 0) {
                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_Continente, function (index, value) {
                                    var Objeto = {
                                        value: value.CONTINENTE,
                                        text: value.CONTINENTE
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {
                $("#ID_RUTA_RPT3").data("kendoComboBox").value("");

                var lObjetoDepart = [];
                var multiselect = $("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoDepart);
                multiselect.value([]);

                var lObjetoCiudad = [];
                var multiselect = $("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoCiudad);
                multiselect.value([]);

                var lObjeto = [];
                var multiselect = $("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

                var lObjetoPais = [];
                var multiselect = $("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoPais);
                multiselect.value([]);

                $("#ID_RUTA_INT_RPT3").data("kendoComboBox").value("");

                var lObjetoCiudadInt = [];
                var multiselect = $("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjetoCiudadInt);
                multiselect.value([]);

            }

        }
    });

    $("#ID_RUTA_RPT3").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_RUTA_RPT3").data("kendoComboBox").value()) != "" && $("#ID_RUTA_RPT3").data("kendoComboBox").value() != null)
                {
                    $("#divRpt1").hide();

                    $.ajax({
                        datatype: 'json',
                        url: '/RptAerodromo/GetDepartamentoNacional',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Ano: $.trim($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value().join()),
                            Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value()),
                            Id_Ruta: $.trim($("#ID_RUTA_RPT3").data("kendoComboBox").value()),
                            Id_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                var l_Departamento = data.l_Departamento;
                                var cant = l_Departamento.length;

                                var lObjeto = [];
                                var multiselect = $("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                var lObjetoCiu = [];
                                var multiselect = $("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjetoCiu);
                                multiselect.value([]);
                                                             
                                if (cant > 0) {
                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_Departamento, function (index, value) {
                                        var Objeto = {
                                            value: value.DEPARTAMENTO,
                                            text: value.DEPARTAMENTO
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                }
                                

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjeto = [];
                    var multiselect = $("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);

                    var lObjetoCiu = [];
                    var multiselect = $("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoCiu);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#l_ID_DEPARTAMENTO_RPT3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

            if ($.trim($("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect").value()) != "" && $("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect").value() != null) {

                $("#divRpt1").hide();

                $.ajax({
                    datatype: 'json',
                    url: '/RptAerodromo/GetCiudadNacional',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Ano: $.trim($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value().join()),
                        Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value().join()),
                        Id_Ruta: $.trim($("#ID_RUTA_RPT3").data("kendoComboBox").value()),
                        Id_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value()),
                        Id_Departamento: $.trim($("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect").value().join())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_Ciudad = data.l_Ciudad;
                            var cant = l_Ciudad.length;

                            var lObjeto = [];
                            var multiselect = $("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);
                            
                            if (cant > 0) {
                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_Ciudad, function (index, value) {
                                    var Objeto = {
                                        value: value.CIUDAD,
                                        text: value.CIUDAD
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });

            } else {
                var lObjeto = [];
                var multiselect = $("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

            }

        }
    });

    $("#l_ID_CIUDAD_RPT3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
            $("#divRpt1").hide();
        }
    });

    $("#l_ID_CONTINENTE_RPT3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
            
            $("#divRpt1").hide();

            if ($.trim($("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect").value()) != "" && $("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/RptAerodromo/GetPais',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Ano: $.trim($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value().join()),
                        Id_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value()),
                        Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value()),
                        Id_Continente: $.trim($("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect").value().join()),
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {
                            var l_Pais = data.l_Pais;
                            var cant = l_Pais.length;

                            var lObjeto = [];
                            var multiselect = $("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);

                            $("#ID_RUTA_INT_RPT3").data("kendoComboBox").value("");

                            var lObjetoCiudadInt = [];
                            var multiselect = $("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoCiudadInt);
                            multiselect.value([]);

                            if (cant > 0) {
                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });
                                $.each(l_Pais, function (index, value) {
                                    var Objeto = {
                                        value: value.PAIS,
                                        text: value.PAIS
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            

                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });


            }
            else {

                var lObjeto = [];
                var multiselect = $("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

            }

        }
    });

    $("#l_ID_PAIS_INT_RPT3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
            $("#divRpt1").hide();
            $("#ID_RUTA_INT_RPT3").data("kendoComboBox").value("");

            var lObjetoCiudadInt = [];
            var multiselect = $("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect");
            multiselect.setDataSource(lObjetoCiudadInt);
            multiselect.value([]);

        }
    });

    $("#ID_RUTA_INT_RPT3").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_RUTA_INT_RPT3").data("kendoComboBox").value()) != "" && $("#ID_RUTA_INT_RPT3").data("kendoComboBox").value() != null) {
                    $("#divRpt1").hide();
                    $.ajax({
                        datatype: 'json',
                        url: '/RptAerodromo/GetCiudadInternacional',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Ano: $.trim($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value().join()),
                            Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value()),
                            Id_Continente: $.trim($("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect").value()),
                            Id_Pais: $.trim($("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect").value()),
                            Id_Ruta: $.trim($("#ID_RUTA_INT_RPT3").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                var l_Ciudad = data.l_Ciudad;
                                var cant = l_Ciudad.length;

                                var lObjeto = [];
                                var multiselect = $("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                if (cant > 0) {
                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });
                                    $.each(l_Ciudad, function (index, value) {
                                        var Objeto = {
                                            value: value.DESCRIPCION,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                }
                                

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                } else {
                    var lObjeto = [];
                    var multiselect = $("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#l_ID_CIUDAD_INT_RPT3").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
            $("#divRpt1").hide();
        }
    });

}


$(document).on("click", "#btnGenerarGrafico", function () {

    if (validarReporte()) {
        $.ajax({
            datatype: 'json',
            url: '/RptAerodromo/GetRpt1',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Ambito: $.trim($("#l_ID_TIPO_AMBITO_RPT1").data("kendoMultiSelect").value().join()),
                Id_Ano: $.trim($("#l_Ano_Id_RPT1").data("kendoMultiSelect").value().join()),
                Id_Origen: $.trim($("#ID_RUTA_RPT1").data("kendoComboBox").value()),
                Id_Ciudad: $.trim($("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect").value())
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    bootbox.alert(data.message);
                } else {
                    ReperteGrafico(data);
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }
    
});

$(document).on("click", "#btnGenerarGrafico2", function () {

    if (validarReporte2()) {
        if (validarReporte2_1()) {
            $.ajax({
                datatype: 'json',
                url: '/RptAerodromo/GetRpt2',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                Id_Ano: $.trim($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value().join()),
                Id_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value()),
                Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value().join()),
                Id_Ruta_Nac: $.trim($("#ID_RUTA_RPT2").data("kendoComboBox").value()),
                Id_Departamento_Nac: $.trim($("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect").value().join()),
                Id_Ciudad_Nac: $.trim($("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect").value().join()),
                Id_Continente: $.trim($("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect").value().join()),
                Id_Pais: $.trim($("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect").value().join()),
                Id_Ruta_Int: $.trim($("#ID_RUTA_INT_RPT2").data("kendoComboBox").value()),
                Id_Ciudad_Int: $.trim($("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect").value().join())
            }),
                beforeSend: function () {
                    bloquoteObject();
            },
                success: function (data) {

                    if (!data.rpta) {
                        bootbox.alert(data.message);
                    } else {
                        ReperteGrafico2(data.l_Reportes);
                    }
                    desbloqObject();
            }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });
        }
        
    }
    


});

$(document).on("click", "#btnGenerarGrafico3", function () {

    if (validarReporte3()) {

        $.ajax({
            datatype: 'json',
            url: '/RptAerodromo/GetRpt3',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                Id_Ano: $.trim($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value().join()),
                Id_Ambito: $.trim($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value()),
                Id_Tipo_Operacion: $.trim($("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value().join()),
                Id_Ruta_Nac: $.trim($("#ID_RUTA_RPT3").data("kendoComboBox").value()),
                Id_Departamento_Nac: $.trim($("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect").value().join()),
                Id_Ciudad_Nac: $.trim($("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect").value().join()),
                Id_Continente: $.trim($("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect").value().join()),
                Id_Pais: $.trim($("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect").value().join()),
                Id_Ruta_Int: $.trim($("#ID_RUTA_INT_RPT3").data("kendoComboBox").value()),
                Id_Ciudad_Int: $.trim($("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect").value().join())
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    bootbox.alert(data.message);
                } else {
                    //ReperteGrafico3(data.l_Reportes);
                    ReperteGrafico3(data);
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }  

});

$(document).on("click", "#btnExpRpt_Op_1", function () {

    if (validarReporte())
    {
        var Id_Ambito = $.trim($("#l_ID_TIPO_AMBITO_RPT1").data("kendoMultiSelect").value().join());
        var Id_Ano = $.trim($("#l_Ano_Id_RPT1").data("kendoMultiSelect").value().join());
        var Id_Origen = $.trim($("#ID_RUTA_RPT1").data("kendoComboBox").value());
        var Id_Ciudad = $.trim($("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect").value())
        var Id_Reporte = $.trim($("#TIPOREPORTE1").val());
                
        var strRuta = "/RptAerodromo/ExportRptEstadistica?"
        strRuta += "Id_Ambito=" + Id_Ambito;
        strRuta += "&Id_Ano=" + Id_Ano;
        strRuta += "&Id_Origen=" + Id_Origen;
        strRuta += "&Id_Ciudad=" + Id_Ciudad;
        strRuta += "&Id_Reporte=" + Id_Reporte;
        window.open(strRuta);

    }
    
});

$(document).on("click", "#btnExpRpt_Op_2", function () {

    if (validarReporte()) {
        var Id_Ambito = $.trim($("#l_ID_TIPO_AMBITO_RPT1").data("kendoMultiSelect").value().join());
        var Id_Ano = $.trim($("#l_Ano_Id_RPT1").data("kendoMultiSelect").value().join());
        var Id_Origen = $.trim($("#ID_RUTA_RPT1").data("kendoComboBox").value());
        var Id_Ciudad = $.trim($("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect").value())
        var Id_Reporte = $.trim($("#TIPOREPORTE2").val());

        var strRuta = "/RptAerodromo/ExportRptEstadistica?"
        strRuta += "Id_Ambito=" + Id_Ambito;
        strRuta += "&Id_Ano=" + Id_Ano;
        strRuta += "&Id_Origen=" + Id_Origen;
        strRuta += "&Id_Ciudad=" + Id_Ciudad;
        strRuta += "&Id_Reporte=" + Id_Reporte;
        window.open(strRuta);
    }

});

$(document).on("click", "#btnExpRpt_Op_3", function () {

    if (validarReporte()) {
        var Id_Ano = $.trim($("#l_Ano_Id").data("kendoMultiSelect").value().join());
        var Id_Ambito = $.trim($("#ID_TIPO_AMBITO").data("kendoComboBox").value());
        var Id_Tipo_Operacion = $.trim($("#ID_FORMATO_OPERACION").data("kendoComboBox").value());
        var Id_Departamento = $.trim($("#XID_DEPARTAMENTO").val());
        var Id_Origen = $.trim($("#ID_RUTA").data("kendoComboBox").value());
        var Id_Oaci = $.trim($("#ID_AERODROMO").data("kendoComboBox").text());
        var Id_Reporte = $.trim($("#TIPOREPORTE3").val());
        var Id_Continente = $.trim($("#ID_CONTINENTE").data("kendoComboBox").value());
        var Id_Pais = $.trim($("#ID_PAIS").data("kendoComboBox").value());
        var Id_Origen_Int = $.trim($("#ID_RUTA_INT").data("kendoComboBox").value());
        var Id_Ciudad = $.trim($("#ID_CIUDAD").data("kendoComboBox").value());

        if (Id_Ambito == 1) {
            var strRuta = "/RptAerodromo/ExportRpt1?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Departamento=" + Id_Departamento;
            strRuta += "&Id_Origen=" + Id_Origen;
            strRuta += "&Id_Oaci=" + Id_Oaci;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        } else {
            var strRuta = "/RptAerodromo/ExportRpt1Int?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Origen_Int=" + Id_Origen_Int;
            strRuta += "&Id_Continente=" + Id_Continente;
            strRuta += "&Id_Pais=" + Id_Pais;
            strRuta += "&Id_Ciudad=" + Id_Ciudad;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        }
    }

});

$(document).on("click", "#btnExpRpt_Op_4", function () {

    if (validarReporte()) {
        var Id_Ano = $.trim($("#l_Ano_Id").data("kendoMultiSelect").value().join());
        var Id_Ambito = $.trim($("#ID_TIPO_AMBITO").data("kendoComboBox").value());
        var Id_Tipo_Operacion = $.trim($("#ID_FORMATO_OPERACION").data("kendoComboBox").value());
        var Id_Departamento = $.trim($("#XID_DEPARTAMENTO").val());
        var Id_Origen = $.trim($("#ID_RUTA").data("kendoComboBox").value());
        var Id_Oaci = $.trim($("#ID_AERODROMO").data("kendoComboBox").text());
        var Id_Reporte = $.trim($("#TIPOREPORTE4").val());
        var Id_Continente = $.trim($("#ID_CONTINENTE").data("kendoComboBox").value());
        var Id_Pais = $.trim($("#ID_PAIS").data("kendoComboBox").value());
        var Id_Origen_Int = $.trim($("#ID_RUTA_INT").data("kendoComboBox").value());
        var Id_Ciudad = $.trim($("#ID_CIUDAD").data("kendoComboBox").value());

        if (Id_Ambito == 1) {
            var strRuta = "/RptAerodromo/ExportRpt1?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Departamento=" + Id_Departamento;
            strRuta += "&Id_Origen=" + Id_Origen;
            strRuta += "&Id_Oaci=" + Id_Oaci;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        } else {
            var strRuta = "/RptAerodromo/ExportRpt1Int?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Origen_Int=" + Id_Origen_Int;
            strRuta += "&Id_Continente=" + Id_Continente;
            strRuta += "&Id_Pais=" + Id_Pais;
            strRuta += "&Id_Ciudad=" + Id_Ciudad;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        }
    }

});

$(document).on("click", "#btnExpRpt2_Op_1", function () {

    if (validarReporte2()) {
        
        var Id_Ano = $.trim($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value().join());
        var Id_Ambito = $.trim($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value());
        var Id_Tipo_Operacion = $.trim($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value().join());
        var Id_Ruta_Nac = $.trim($("#ID_RUTA_RPT2").data("kendoComboBox").value());
        var Id_Depart_Nac = $.trim($("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect").value().join());
        var Id_Ciudad_Nac = $.trim($("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect").value().join());
        var Id_Continente = $.trim($("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect").value().join());
        var Id_Pais = $.trim($("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect").value().join());
        var Id_Ruta_Int = $.trim($("#ID_RUTA_INT_RPT2").data("kendoComboBox").value());
        var Id_Ciudad_Int = $.trim($("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect").value().join());
        var Id_Reporte = $.trim($("#TIPOREPORTE1").val());

        if (Id_Ambito == 1) {
            var strRuta = "/RptAerodromo/ExportRpt1?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Ambito=" + Id_Ambito;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Ruta_Nac=" + Id_Ruta_Nac;
            strRuta += "&Id_Depart_Nac=" + Id_Depart_Nac;
            strRuta += "&Id_Ciudad_Nac=" + Id_Ciudad_Nac;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        } else {
            var strRuta = "/RptAerodromo/ExportRpt1Int?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Ambito=" + Id_Ambito;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Continente=" + Id_Continente;
            strRuta += "&Id_Pais=" + Id_Pais;
            strRuta += "&Id_Ruta_Int=" + Id_Ruta_Int;
            strRuta += "&Id_Ciudad_Int=" + Id_Ciudad_Int;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        }

    }

});

$(document).on("click", "#btnExpRpt2_Op_2", function () {

    if (validarReporte2()) {

        var Id_Ano = $.trim($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value().join());
        var Id_Ambito = $.trim($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value());
        var Id_Tipo_Operacion = $.trim($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value().join());
        var Id_Ruta_Nac = $.trim($("#ID_RUTA_RPT2").data("kendoComboBox").value());
        var Id_Depart_Nac = $.trim($("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect").value().join());
        var Id_Ciudad_Nac = $.trim($("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect").value().join());
        var Id_Continente = $.trim($("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect").value().join());
        var Id_Pais = $.trim($("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect").value().join());
        var Id_Ruta_Int = $.trim($("#ID_RUTA_INT_RPT2").data("kendoComboBox").value());
        var Id_Ciudad_Int = $.trim($("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect").value().join());
        var Id_Reporte = $.trim($("#TIPOREPORTE4").val());

        if (Id_Ambito == 1) {
            var strRuta = "/RptAerodromo/ExportRpt1?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Ambito=" + Id_Ambito;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Ruta_Nac=" + Id_Ruta_Nac;
            strRuta += "&Id_Depart_Nac=" + Id_Depart_Nac;
            strRuta += "&Id_Ciudad_Nac=" + Id_Ciudad_Nac;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        } else {
            var strRuta = "/RptAerodromo/ExportRpt1Int?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Ambito=" + Id_Ambito;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Continente=" + Id_Continente;
            strRuta += "&Id_Pais=" + Id_Pais;
            strRuta += "&Id_Ruta_Int=" + Id_Ruta_Int;
            strRuta += "&Id_Ciudad_Int=" + Id_Ciudad_Int;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        }

    }

});

$(document).on("click", "#btnExpRpt3_Op_1", function () {

    if (validarReporte3()) {
               
        var Id_Ano = $.trim($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value().join());
        var Id_Ambito = $.trim($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value());
        var Id_Tipo_Operacion = $.trim($("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value().join());
        var Id_Ruta_Nac = $.trim($("#ID_RUTA_RPT3").data("kendoComboBox").value());
        var Id_Depart_Nac = $.trim($("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect").value().join());
        var Id_Ciudad_Nac = $.trim($("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect").value().join());
        var Id_Continente = $.trim($("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect").value().join());
        var Id_Pais = $.trim($("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect").value().join());
        var Id_Ruta_Int = $.trim($("#ID_RUTA_INT_RPT3").data("kendoComboBox").value());
        var Id_Ciudad_Int = $.trim($("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect").value().join());
        var Id_Reporte = $.trim($("#TIPOREPORTE1").val());

        if (Id_Ambito == 1) {
            var strRuta = "/RptAerodromo/ExportRpt1?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Ambito=" + Id_Ambito;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Ruta_Nac=" + Id_Ruta_Nac;
            strRuta += "&Id_Depart_Nac=" + Id_Depart_Nac;
            strRuta += "&Id_Ciudad_Nac=" + Id_Ciudad_Nac;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        } else {
            var strRuta = "/RptAerodromo/ExportRpt1Int?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Ambito=" + Id_Ambito;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Continente=" + Id_Continente;
            strRuta += "&Id_Pais=" + Id_Pais;
            strRuta += "&Id_Ruta_Int=" + Id_Ruta_Int;
            strRuta += "&Id_Ciudad_Int=" + Id_Ciudad_Int;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        }

    }

});

$(document).on("click", "#btnExpRpt3_Op_2", function () {

    if (validarReporte3()) {
        var Id_Ano = $.trim($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value().join());
        var Id_Ambito = $.trim($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value());
        var Id_Tipo_Operacion = $.trim($("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value().join());
        var Id_Ruta_Nac = $.trim($("#ID_RUTA_RPT3").data("kendoComboBox").value());
        var Id_Depart_Nac = $.trim($("#l_ID_DEPARTAMENTO_RPT3").data("kendoMultiSelect").value().join());
        var Id_Ciudad_Nac = $.trim($("#l_ID_CIUDAD_RPT3").data("kendoMultiSelect").value().join());
        var Id_Continente = $.trim($("#l_ID_CONTINENTE_RPT3").data("kendoMultiSelect").value().join());
        var Id_Pais = $.trim($("#l_ID_PAIS_INT_RPT3").data("kendoMultiSelect").value().join());
        var Id_Ruta_Int = $.trim($("#ID_RUTA_INT_RPT3").data("kendoComboBox").value());
        var Id_Ciudad_Int = $.trim($("#l_ID_CIUDAD_INT_RPT3").data("kendoMultiSelect").value().join());
        var Id_Reporte = $.trim($("#TIPOREPORTE4").val());

        if (Id_Ambito == 1) {
            var strRuta = "/RptAerodromo/ExportRpt1?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Ambito=" + Id_Ambito;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Ruta_Nac=" + Id_Ruta_Nac;
            strRuta += "&Id_Depart_Nac=" + Id_Depart_Nac;
            strRuta += "&Id_Ciudad_Nac=" + Id_Ciudad_Nac;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        } else {
            var strRuta = "/RptAerodromo/ExportRpt1Int?"
            strRuta += "Id_Ano=" + Id_Ano;
            strRuta += "&Id_Ambito=" + Id_Ambito;
            strRuta += "&Id_Tipo_Operacion=" + Id_Tipo_Operacion;
            strRuta += "&Id_Continente=" + Id_Continente;
            strRuta += "&Id_Pais=" + Id_Pais;
            strRuta += "&Id_Ruta_Int=" + Id_Ruta_Int;
            strRuta += "&Id_Ciudad_Int=" + Id_Ciudad_Int;
            strRuta += "&Id_Reporte=" + Id_Reporte;
            window.open(strRuta);
        }

    }

});

$(document).on("click", "#btnExportarGrafico2", function () {

    var Id_Ano = $('#anio').val();

    var strRuta = "/RptAerodromo/ExportRpt2?"
    strRuta += "Id_Ano=" + Id_Ano;

    window.open(strRuta);


});

function validarReporte()
{
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_ID_TIPO_AMBITO_RPT1").data("kendoMultiSelect").value() == null || $("#l_ID_TIPO_AMBITO_RPT1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_ID_TIPO_AMBITO_RPT1_taglist l_ID_TIPO_AMBITO_RPT1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_ID_TIPO_AMBITO_RPT1": [{ ErrorMessage: "Debe seleccionar una ambito como mínimo" }] })
    }
    if ($("#l_Ano_Id_RPT1").data("kendoMultiSelect").value() == null || $("#l_Ano_Id_RPT1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_Ano_Id_RPT1_taglist l_Ano_Id_RPT1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_Ano_Id_RPT1": [{ ErrorMessage: "Debe seleccionar una año como mínimo" }] })
    }
    if ($("#ID_RUTA_RPT1").data("kendoComboBox").value() == null || $("#ID_RUTA_RPT1").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_RUTA_RPT1_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_RUTA_RPT1": [{ ErrorMessage: "Debe seleccionar el tipo de ruta" }] })
    }
    if ($("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect").value() == null || $("#l_ID_CIUDAD_RPT1").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_ID_CIUDAD_RPT1_taglist l_ID_CIUDAD_RPT1_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_ID_CIUDAD_RPT1": [{ ErrorMessage: "Debe seleccionar una ciudad como mínimo" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function validarReporte2() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value() == null || $("#l_Ano_Id_RPT2").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_Ano_Id_RPT2_taglist l_Ano_Id_RPT2_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_Ano_Id_RPT2": [{ ErrorMessage: "Debe seleccionar una año como mínimo" }] })
    }
    if ($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value() == null || $("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_AMBITO_RPT2_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_AMBITO_RPT2": [{ ErrorMessage: "Debe seleccionar el tipo de ambito" }] })
    }
    if ($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value() == null || $("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_ID_FORMATO_OPERACION_RPT2_taglist l_ID_FORMATO_OPERACION_RPT2_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_ID_FORMATO_OPERACION_RPT2": [{ ErrorMessage: "Debe seleccionar una tipo de operación como mínimo" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function validarReporte2_1() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    
    if ($("#ID_TIPO_AMBITO_RPT2").data("kendoComboBox").value() == 1)
    {
        if ($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value() == null || $("#l_Ano_Id_RPT2").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_Ano_Id_RPT2_taglist l_Ano_Id_RPT2_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_Ano_Id_RPT2": [{ ErrorMessage: "Debe seleccionar una año como mínimo" }] })
        }
        if ($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value() == null || $("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_ID_FORMATO_OPERACION_RPT2_taglist l_ID_FORMATO_OPERACION_RPT2_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_ID_FORMATO_OPERACION_RPT2": [{ ErrorMessage: "Debe seleccionar una tipo de operación como mínimo" }] })
        }
        if ($("#ID_RUTA_RPT2").data("kendoComboBox").value() == null || $("#ID_RUTA_RPT2").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_RUTA_RPT2_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_RUTA_RPT2": [{ ErrorMessage: "Debe seleccionar la ruta" }] })
        }
        if ($("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect").value() == null || $("#l_ID_DEPARTAMENTO_RPT2").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_ID_DEPARTAMENTO_RPT2_taglist l_ID_DEPARTAMENTO_RPT2_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_ID_DEPARTAMENTO_RPT2": [{ ErrorMessage: "Debe seleccionar un departamento como mínimo" }] })
        }
        if ($("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect").value() == null || $("#l_ID_CIUDAD_RPT2").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_ID_CIUDAD_RPT2_taglist l_ID_CIUDAD_RPT2_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_ID_CIUDAD_RPT2": [{ ErrorMessage: "Debe seleccionar una ciudad como mínimo" }] })
        }

    }
    else
    {
        if ($("#l_Ano_Id_RPT2").data("kendoMultiSelect").value() == null || $("#l_Ano_Id_RPT2").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_Ano_Id_RPT2_taglist l_Ano_Id_RPT2_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_Ano_Id_RPT2": [{ ErrorMessage: "Debe seleccionar una año como mínimo" }] })
        }
        if ($("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value() == null || $("#l_ID_FORMATO_OPERACION_RPT2").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_ID_FORMATO_OPERACION_RPT2_taglist l_ID_FORMATO_OPERACION_RPT2_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_ID_FORMATO_OPERACION_RPT2": [{ ErrorMessage: "Debe seleccionar una tipo de operación como mínimo" }] })
        }
        if ($("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect").value() == null || $("#l_ID_CONTINENTE_RPT2").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_ID_CONTINENTE_RPT2_taglist l_ID_CONTINENTE_RPT2_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_ID_CONTINENTE_RPT2": [{ ErrorMessage: "Debe seleccionar un continente como mínimo" }] })
        }
        if ($("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect").value() == null || $("#l_ID_PAIS_INT_RPT2").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_ID_PAIS_INT_RPT2_taglist l_ID_PAIS_INT_RPT2_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_ID_PAIS_INT_RPT2": [{ ErrorMessage: "Debe seleccionar un país como mínimo" }] })
        }
        if ($("#ID_RUTA_INT_RPT2").data("kendoComboBox").value() == null || $("#ID_RUTA_INT_RPT2").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_RUTA_INT_RPT2_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_RUTA_INT_RPT2": [{ ErrorMessage: "Debe seleccionar la ruta" }] })
        }
        if ($("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect").value() == null || $("#l_ID_CIUDAD_INT_RPT2").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_ID_CIUDAD_INT_RPT2_taglist l_ID_CIUDAD_INT_RPT2_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_ID_CIUDAD_INT_RPT2": [{ ErrorMessage: "Debe seleccionar una ciudad como mínimo" }] })
        }
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}


function validarReporte3() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_Ano_Id_RPT3").data("kendoMultiSelect").value() == null || $("#l_Ano_Id_RPT3").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_Ano_Id_RPT3_taglist l_Ano_Id_RPT3_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_Ano_Id_RPT3": [{ ErrorMessage: "Debe seleccionar una año como mínimo" }] })
    }
    if ($("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value() == null || $("#ID_TIPO_AMBITO_RPT3").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_AMBITO_RPT3_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_AMBITO_RPT3": [{ ErrorMessage: "Debe seleccionar el tipo de ambito" }] })
    }
    if ($("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value() == null || $("#l_ID_FORMATO_OPERACION_RPT3").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_ID_FORMATO_OPERACION_RPT3_taglist l_ID_FORMATO_OPERACION_RPT3_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_ID_FORMATO_OPERACION_RPT3": [{ ErrorMessage: "Debe seleccionar el tipo de operación" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}