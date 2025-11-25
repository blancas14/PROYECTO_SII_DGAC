$(document).ready(function () {

    $(window).load(function () {

        $("#descripcion").focus();

        cargarGridInfraccion();

        $("#btnBuscarInfraccion").click(function () {
            if (ValidaCampos()) {
                cargarGridInfraccion();
            }
        });

        $("#FEC_HECHO_INI").css("width", "100%").kendoDatePicker();
        $("#FEC_HECHO_INI").kendoMaskedTextBox({
            mask: "00/00/0000"
        });

        $("#FEC_HECHO_FIN").css("width", "100%").kendoDatePicker();
        $("#FEC_HECHO_FIN").kendoMaskedTextBox({
            mask: "00/00/0000"
        });

        $('#NUM_DOC_TRAMITE_BUS').keypress(function (e) {
            if (e.keyCode == 13) {
                cargarGridInfraccion();
            }
        });

        $("#XID_TIPO_INFRACTOR_CONSULTA").css("width", "100%").kendoComboBox({
            dataTextField: "DESCRIPCION",
            dataValueField: "XID_TIPO_INFRACTOR",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {
                    if ($.trim($("#XID_TIPO_INFRACTOR_CONSULTA").data("kendoComboBox").value()) != "" && $("#XID_TIPO_INFRACTOR_CONSULTA").data("kendoComboBox").value() != null) {
                        var data_tipo_infractor = $("#XID_TIPO_INFRACTOR_CONSULTA").val();

                        $.ajax({
                            datatype: 'json',
                            url: '/InfraccionAereo/GetInfractor',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                Id_Tipo_Infractor: data_tipo_infractor,
                                flg_aprobado:'0'
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                if (!data.rpta) {
                                    errorAddModelo("divErrorInfraccion", "ulListaInfraccion", data.errores);
                                } else {

                                    console.log(data);
                                    
                                    var l_T_MAE_INFRACTOR = data.l_T_MAE_INFRACTOR;
                                    var cant = l_T_MAE_INFRACTOR.length;


                                    var lObjeto = [];
                                    var multiselect = $("#l_Mae_Infractor").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);

                                    if (cant > 0) {
                                        lObjeto.push({
                                            value: 0,
                                            text: "TODOS"
                                        });

                                        $.each(l_T_MAE_INFRACTOR, function (index, value) {
                                            var Objeto = {
                                                value: value.ID_INFRACTOR,
                                                text: value.DESCRIPCION
                                            }
                                            lObjeto.push(Objeto);
                                        });
                                        var multiselect = $("#l_Mae_Infractor").data("kendoMultiSelect");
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
                        var multiselect = $("#l_Mae_Infractor").data("kendoMultiSelect");
                        multiselect.setDataSource(lObjeto);
                        multiselect.value([]);

                        var lObjeto1 = [];
                        var multiselect1 = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect");
                        multiselect1.setDataSource(lObjeto1);
                        multiselect1.value([]);
                    }

                    var lObjeto1 = [];
                    var multiselect1 = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect");
                    multiselect1.setDataSource(lObjeto1);
                    multiselect1.value([]);
                }
            },
        });


        $("#l_Mae_Infractor").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                console.log($("#l_Mae_Infractor").data("kendoMultiSelect").value().indexOf(0));
                if ($("#l_Mae_Infractor").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                    this.value([0]);
                }
                if ($("#l_Mae_Infractor").data("kendoMultiSelect").value() != null && $("#l_Mae_Infractor").data("kendoMultiSelect").value() != "") {
                    var id_Infractor = $("#l_Mae_Infractor").data("kendoMultiSelect").value().join();
                    var data_tipo_infractor = $("#XID_TIPO_INFRACTOR_CONSULTA").val();

                    $.ajax({
                        datatype: 'json',
                        url: '/InfraccionAereo/GetCategoria',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Tipo_Infractor: data_tipo_infractor,
                            flg_aprobado: '0',
                            id_Infractor: id_Infractor
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorInfraccion", "ulListaInfraccion", data.errores);
                            } else {

                                console.log(data);

                                var l_T_MAE_TIPO_INFRACCION = data.l_T_MAE_TIPO_INFRACCION;
                                var cant = l_T_MAE_TIPO_INFRACCION.length;


                                var lObjeto = [];
                                var multiselect = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                if (cant > 0) {
                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });

                                    $.each(l_T_MAE_TIPO_INFRACCION, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_TIPO_INFRACCION,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect");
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
            }
        });

        $("#l_T_Mae_Tipo_Infraccion").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            change: function (e) {

                console.log($("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect").value().indexOf(0));
                if ($("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                    this.value([0]);
                }
            }
        });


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


        $("#gridInfraccion").on("click", ".k-grid-RptModificar", function (e) {
            e.preventDefault();
            var grid = $("#gridInfraccion").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            console.log(dataItem);


            var url = "/InfraccionAereo/Infraccion?Index=" + dataItem.XID_INFRACCION;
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
      

        $("#gridInfraccion").on("click", ".k-grid-RptAprobar", function (e) {
            e.preventDefault();
            var grid = $("#gridInfraccion").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            console.log(dataItem);


            var url = "/InfraccionAereo/AprobarInfraccion?Index=" + dataItem.XID_INFRACCION;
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

        $("#gridInfraccion").on("click", ".k-grid-RptEliminar", function (e) {
            e.preventDefault();
            var grid = $("#gridInfraccion").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

            if (dataItem != null) {
                bootbox.confirm("¿Estas seguro de dar de baja el Expediente, el cual corresponde a <b>" + dataItem.NOMBRE_INFRACTOR + "</b>?", function (result) {
                    if (result) {
                        var url = "/InfraccionAereo/DeleteInfraccion";

                        $.ajax({
                            url: url,
                            data: {
                                XID_INFRACCION: dataItem.XID_INFRACCION
                            },
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                desbloqObject();
                                if (!data.rpta) {
                                    errorAddModelo("divErrorInfraccion", "ulListaInfraccion", data.errores);
                                } else {
                                    cargarGridInfraccion();
                                }
                            }
                        });

                    }
                });

            }
            else {
                bootbox.alert("Debe Seleccionar un registro");
            }



        });


    });

    $("#addNewInfraccionMultiple").click(function () {
        var url = $(this).attr('data-url');
        $(location).attr("href", url);
    });

    $("#btnAprobarInfraccion").bind("click", function () {

        var grid = $("#gridInfraccion").data("kendoGrid");
        var selectedRows = $(".k-state-selected", "#gridInfraccion");
        var selectedItem = grid.dataItem(selectedRows[0]);

        if (selectedItem != undefined) {

            bootbox.confirm("¿Estas seguro de Aprobar las Infracciones Seleccionadas?", function (result) {
                if (result) {

                    var ListBandeja = [];


                    $.each(checkedIds, function (index, item) {

                        var T_GENM_INFRACCION = {
                            ID_INFRACCION: 0,
                            XID_INFRACCION: item.XID_INFRACCION
                        }

                        ListBandeja.push(T_GENM_INFRACCION);

                    });

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/InfraccionAereo/AprobarInfracciones',
                        type: 'POST',
                        data: JSON.stringify({ LBandeja: ListBandeja }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorInfraccion", "ulListaInfraccion", data.errores);
                            } else {
                                cargarGridInfraccion();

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

        }
        else {
            bootbox.alert("Seleccione almenos una infraccion a aprobar");
        }

    });

});

function ValidaCampos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FEC_HECHO_INI").data("kendoDatePicker").value() == null || $.trim($("#FEC_HECHO_INI").data("kendoDatePicker").value()) == "") {
        flg = false;
        $("#FEC_HECHO_INI").parents("span").addClass("valError");
        objData.push({ "FEC_HECHO_INI": [{ ErrorMessage: "Debe Ingresar la Fecha de Inicio" }] })
    }

    if ($("#FEC_HECHO_FIN").data("kendoDatePicker").value() == null || $.trim($("#FEC_HECHO_FIN").data("kendoDatePicker").value()) == "") {
        flg = false;
        $("#FEC_HECHO_FIN").parents("span").addClass("valError");
        objData.push({ "FEC_HECHO_FIN": [{ ErrorMessage: "Debe Ingresar la Fecha FIn" }] })
    }


    if (flg) {
        $("#divErrorInfraccion").hide();
    }
    else {
        $("#divErrorInfraccion").html('<strong>No se puede Consultar</strong><ul id="ulListaInfraccion"></ul>');
        errorAddJS("divErrorInfraccion", "ulListaInfraccion", objData)
    }

    return flg;
}

var checkedIds = {};

function selectRow() {
    var checked = this.checked,
    row = $(this).closest("tr"),
    grid = $("#gridInfraccion").data("kendoGrid"),
    dataItem = grid.dataItem(row);

    if (checked) {
        //-select the row
        row.addClass("k-state-selected");
        checkedIds[dataItem.XID_INFRACCION] = { "XID_INFRACCION": dataItem.XID_INFRACCION };

    } else {
        //-remove selection
        delete checkedIds[dataItem.XID_INFRACCION];
        row.removeClass("k-state-selected");
    }

}

function cargarGridInfraccion() {

    var id_tipo_infractor = $("#XID_TIPO_INFRACTOR_CONSULTA").val();
    console.log(id_tipo_infractor);

    var id_infractor = $("#l_Mae_Infractor").val();
    if (id_infractor == null) { id_infractor = "0"; }
    else { id_infractor = $("#l_Mae_Infractor").data("kendoMultiSelect").value().join(); }
    console.log(id_infractor);

    var cat_infraccion = $("#l_T_Mae_Tipo_Infraccion").val();
    if (cat_infraccion == null) { cat_infraccion = "0"; }
    else { cat_infraccion = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect").value().join(); }
    console.log(cat_infraccion);

    bloquoteObject();

    checkedIds = {};

    $("#gridInfraccion").html('');

    
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InfraccionAereo/ListarInfraccion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    In_Id_TipoInfractor: id_tipo_infractor
                    , In_Id_Infractor: id_infractor
                    , In_Id_Categoria: cat_infraccion
                    , flg_aprobado: '0'
                    , str_fec_ini: $('#FEC_HECHO_INI').val()
                    , str_fec_fin: $('#FEC_HECHO_FIN').val()
                    , num_doc_tramite: $('#NUM_DOC_TRAMITE_BUS').val()
                    , page: options.page
                    , pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GENM_INFRACCION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_INFRACCION: { type: "string" },
                    DESC_DOC_TRAMITE: { type: "string" },
                    DESC_T_INFRACCION: { type: "string" },
                    NOMBRE_INFRACTOR: { type: "string" },
                    STR_FFEC_HECHO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 20,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridInfraccion").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        dataBound: function () {
            $.unblockUI();
            var count = grid.dataSource.total();
            if (count == 0) {
                bootbox.alert("Sin registros");
            }
        },
        columns: [
            {
                title: "<input id='header-chb', type='checkbox', class='check-box' />",
                width: 30,
                template: "# if(FLG_ESTADO == true) {# <input type='checkbox' id='chbTodos1' class='checkbox' /> #} else {# <div>&nbsp;</div> #} #",
                field: "XID_INFRACCION"
            },{
                title: "XID_INFRACCION",
                width: 50,
                hidden:true,
                field: "XID_INFRACCION"
            }, {
                title: "<div align=center><strong>DOCUMENTO</strong></div>",
                width: 150,
                field: "DESC_DOC_TRAMITE"
            }, {
                title: "<div align=center><strong>TIPO INFRACTOR</strong></div>",
                width: 150,
                field: "DESC_T_INFRACCION"
            }, {
                title: "<div align=center><strong>NOMBRE INFRACTOR</strong></div>",
                width: 250,
                field: "NOMBRE_INFRACTOR"
            }, {
                title: "<div align=center><strong>F. HECHO</strong></div>",
                width: 100,
                field: "STR_FFEC_HECHO"
            }, {
                title: "<div align=center><strong>ACTIVO</strong></div>",
                width: 80,
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                field: "FLG_ESTADO"
            }, {
                title: "<div align=center><strong>ACCIONES</strong></div>",
                template: "<div align=center> " +
                          "# if (FLG_ESTADO == true) {# <a class='btn btn-primary btn-xs k-grid-RptModificar' data-toggle='tooltip' data-placement='bottom' title='Modificar Infracción'><span class='glyphicon glyphicon-edit'></span></a># }# " +
                          "# if (FLG_ESTADO == true) {# <a class='btn btn-success btn-xs k-grid-RptAprobar' data-toggle='tooltip' data-placement='bottom' title='Ver Detalle de la Infracción'><span class='glyphicon glyphicon-camera'></span></a># }# " +
                          "# if (FLG_ESTADO == true) {# <a class='btn btn-danger btn-xs k-grid-RptEliminar' data-toggle='tooltip' data-placement='bottom' title='Dar de baja'><span class='glyphicon glyphicon-remove'></span></a># }# " +
                          "</div>",
                width: 100
            }]
    }).data("kendoGrid");

    grid.table.on("click", ".checkbox", selectRow);


    $('#header-chb').change(function (ev) {
        console.log('check');
        var checked = ev.target.checked;
        $('.checkbox').each(function (idx, item) {
            if (checked) {
                if (!($(item).closest('tr').is('.k-state-selected'))) {
                    $(item).click();
                }
            } else {
                if ($(item).closest('tr').is('.k-state-selected')) {
                    $(item).click();
                }
            }
        });
    });
    
}