$(document).ready(function () {

    $("#XID_ANIO").css("width", "100%").kendoComboBox({
        placeholder: "[TODOS]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                cargarGridTipoInspecEmpCoordDSAirOpe();
                /*
                $.ajax({
                    datatype: 'json',
                    url: '/TipoInspectorEmpCoordDS/ListarTipoInspecEmpCoordDSAirOpe',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        objTIPOINSPECTORDS: $('#txtIdInspectorEmpsDS').val(),
                        objINSPECTOR: $('#txtInspectorDS').val(),
                        objAnio: $('#XID_ANIO').val()                        
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorTipoInspectorEmpCoordiDS", "ulListaErrorTipoInspectorEmpCooridDS", data.errores);
                        } else {
                            
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });
                */
            }
        }
    });

    cargarGridTipoInspecEmpCoordDSAirOpe();

    $("#addNewEmpresaGiroAirOpe").click(function () {

        var url = $(this).attr('data-url');
        modalAjaxRequestGet2(url, "", "", "");

    });

    $("#gridTipoInspecEmpCoordDSAirOpe").on("click", ".k-grid-EditarTipoEmpAirOpe", function (e) {
        e.preventDefault();
        var grid = $("#gridTipoInspecEmpCoordDSAirOpe").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem.XPERSONA_JURIDICA);


        var url = '/TipoInspectorEmpCoordDS/EmpresaGiroAirOpe?Index=' + dataItem.XPERSONA_JURIDICA + '^' + dataItem.XTIPO_INSPECTOR_DS + '^' + dataItem.XINSPECTOR;
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal2";
        var seccionContenedor = ".contenedor2";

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
                bloquoteModal();
            },
            success: function (data) {

                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
                desbloqObject();
                desbloqModal();

            }
        });

    });

    $("#gridTipoInspecEmpCoordDSAirOpe").on("click", ".k-grid-EliminarTipoEmpAirOpe", function (e) {
        e.preventDefault();
        var grid = $("#gridTipoInspecEmpCoordDSAirOpe").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem.XPERSONA_JURIDICA);


        var T_GENM_TIPO_INSPECTOR_EMP_DS = {
            ID_TIPO_INSPECTOR_EMP: 0,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XPERSONA_JURIDICA: dataItem.XPERSONA_JURIDICA,
            XTIPO_INSPECTOR_DS: dataItem.XTIPO_INSPECTOR_DS,
            XINSPECTOR: dataItem.XINSPECTOR

        }

        bootbox.confirm("¿Desea eliminar la asociación de empresa con giro?", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/TipoInspectorEmpCoordDS/EliminarAsociacionEmpresa',
                    type: 'POST',
                    data: JSON.stringify({ obj_Tipo_Insp_Emp_DS: T_GENM_TIPO_INSPECTOR_EMP_DS }),
                    beforeSend: function () {
                        bloquoteObject();
                        bloquoteModal();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorTipoInspectorEmpCoordiDS", "ulListaErrorTipoInspectorEmpCooridDS", data.errores);
                        } else {

                            $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').dataSource.read();
                            $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').refresh();

                        }

                        desbloqObject();
                        desbloqModal();

                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });

            }
        });

    });

});

function cargarGridTipoInspecEmpCoordDSAirOpe() {

    $("#gridTipoInspecEmpCoordDSAirOpe").html('');
    var dataSourceTipoInspecEmpCoordDSAirOpe = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: "POST",
                url: "/TipoInspectorEmpCoordDS/ListarTipoInspecEmpCoordDSAirOpe",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objTIPOINSPECTORDS: $('#txtIdInspectorEmpsDS').val(), objINSPECTOR: $('#txtInspectorDS').val(), objAnio: $('#XID_ANIO').val() });
            }
        },
        schema: {
            data: "l_GENM_TIPO_INSPECTOR_EMP_DS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XPERSONA_JURIDICA: { type: "string" },
                    XTIPO_INSPECTOR_DS: { type: "string" },
                    XINSPECTOR: { type: "string" },
                    XRAZONSOCIAL: { type: "string" },
                    ABREVIACION: { type: "string" }
                }
            }
        },
        //pageSize: 10,
        //serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridTipoInspecEmpCoordDSAirOpe").kendoGrid({

        dataSource: dataSourceTipoInspecEmpCoordDSAirOpe,
        scrollable: true,
        detailTemplate: '<div class="gridDetTipoInspecEmpCoordDSAirOpe"></div>',
        detailInit: detailInit,
        columns: [
            {
                field: "XPERSONA_JURIDICA",
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "XTIPO_INSPECTOR_DS",
                title: "ID_TIPO_INSPECTOR_DS",
                hidden: true
            }, {
                field: "XINSPECTOR",
                title: "ID_INSPECTOR",
                hidden: true
            }, {
                field: "XRAZONSOCIAL",
                title: "RAZÓN SOCIAL",
                flex: 1
            }/*, {
                title: "<div align=center>ACCIONES</div>",
                template: "<div align=center> " +                          
                          "<a class='btn btn-primary btn-xs k-grid-EliminarTipoEmpAirOpe' data-toggle='tooltip' data-placement='bottom' title='Eliminar Asociación'><span class='glyphicon glyphicon-trash'></span></a>" +
                          "</div>",
                width: 100
            }*/]
    }).data("kendoGrid");


}

function detailInit(e) {

    var cord_tec = $("#txtCoordTec").val();

    var dataSourceGiroHabDet = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: "POST",
                url: "/TipoInspectorEmpCoordDS/ListarDetTipoInspecEmpCoordDSAirOpe",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objTipoInspectorDS: e.data.XTIPO_INSPECTOR_DS, objInspector: e.data.XINSPECTOR, objPersonaJuridica: e.data.XPERSONA_JURIDICA, objAnio: $('#XID_ANIO').val() });
            }
        },
        schema: {
            data: "l_GENM_DET_TIPO_INSPECTOR_EMP_DS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XTIPO_INSPECTOR_EMP_DS: { type: "string" },
                    DESCRIPCION_GIRO: { type: "string" },
                    XFECHA_INICIO: { type: "string" },
                    XFECHA_FIN: { type: "string" },
                    FLG_ESTADO: { type: "boolean" },
                    XID_TIPO_INSPECTOR: { type: "string" },
                    FLG_ANIO: { type: "string" }

                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });

    var detailRow = e.detailRow;


    if (cord_tec == 49) {
        detailRow.find(".gridDetTipoInspecEmpCoordDSAirOpe").kendoGrid({

            dataSource: dataSourceGiroHabDet,
            scrollable: false,
            sortable: true,
            columns: [
                {
                    field: "XTIPO_INSPECTOR_EMP_DS",
                    title: "ID_TIPO_INSPECTOR_EMP",
                    hidden: true
                },{
                    field: "FLG_ANIO",
                    hidden: true
                }, {
                    field: "DESCRIPCION_GIRO",
                    title: "GIRO",
                    flex: 1
                }, {
                    field: "XFECHA_INICIO",
                    title: "FECHA INICIO",
                    width: 120
                }, {
                    field: "XFECHA_FIN",
                    title: "FECHA FIN",
                    width: 100
                }, {
                    field: "XID_TIPO_INSPECTOR",
                    title: "T. INSPECTOR",
                    attributes: { style: "text-align:center;" },
                    width: 120
                }, {
                    field: "FLG_ESTADO",
                    title: "ACTIVO?",
                    template: "# if (FLG_ESTADO == true) {# <span class='badge badge-success'>SI</span> # } else {# <span class='badge badge-danger'>NO</span> #} #",
                    //template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                    width: 80
                },/* {
                    title: "<div align=center>ACCIONES</div>",
                    template: "<div align=center> " +                          
                              "<a class='btn btn-primary btn-xs k-grid-UpdateTipoEmpAirOpe' data-toggle='tooltip' data-placement='bottom' title='Editar'><span class='glyphicon glyphicon-edit'></span></a>" +
                              "</div>",
                    width: 100
                }, */{
                    command: [{
                        name: "edit",
                        text: " ",
                        template: "<div align=center><a class='btn btn-primary btn-xs k-grid-edit k-grid-update' data-toggle='tooltip' data-placement='bottom' title='Editar'><span class='glyphicon glyphicon-edit'></span></a></div>",
                        click: EditarGiroHabilitacion
                    },
                    {
                        name: "delete",
                        text: " ",
                        template: "<div align=center><a class='btn btn-primary btn-xs k-grid-delete' data-toggle='tooltip' data-placement='bottom' title='Eliminar'><span class='glyphicon glyphicon-trash'></span></a></div>",
                        //template: "#if ( XID_TIPO_INSPECTOR == '1'){ # <a class='btn btn-primary btn-xs k-grid-delete' data-toggle='tooltip' data-placement='bottom' title='Eliminar'><span class='glyphicon glyphicon-trash'></span></a> # } #",
                        click: EliminarGiroHabilitacion
                    }],
                    title: "<div align=center>ACCIONES</div>",
                    width: "100px"
                }]
        });
    }
    else {
        detailRow.find(".gridDetTipoInspecEmpCoordDSAirOpe").kendoGrid({

            dataSource: dataSourceGiroHabDet,
            scrollable: false,
            sortable: true,
            columns: [
                {
                    field: "XTIPO_INSPECTOR_EMP_DS",
                    title: "ID_TIPO_INSPECTOR_EMP",
                    hidden: true
                }, {
                    field: "FLG_ANIO",
                    hidden: true
                }, {
                    field: "DESCRIPCION_GIRO",
                    title: "GIRO",
                    flex: 1
                }, {
                    field: "XFECHA_INICIO",
                    title: "FECHA INICIO",
                    width: 120
                }, {
                    field: "XFECHA_FIN",
                    title: "FECHA FIN",
                    width: 100
                },{
                    field: "XID_TIPO_INSPECTOR",
                    title: "T. INSPECTOR",
                    attributes: { style: "text-align:center;" },
                    width: 120
                }, {
                    field: "FLG_ESTADO",
                    title: "ACTIVO?",
                    template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                    width: 80
                }, {
                    command: [{
                        name: "edit",
                        text: " ",
                        template: "<div align=center><a class='btn btn-primary btn-xs k-grid-edit k-grid-update' data-toggle='tooltip' data-placement='bottom' title='Editar'><span class='glyphicon glyphicon-edit'></span></a></div>",
                        click: EditarGiroHabilitacion
                    },
                    {
                        name: "delete",
                        text: " ",
                        template: "<div align=center><a class='btn btn-primary btn-xs k-grid-delete' data-toggle='tooltip' data-placement='bottom' title='Eliminar'><span class='glyphicon glyphicon-trash'></span></a></div>",
                        //template: "#if ( FLG_ANIO == '1'){ # <div align=center><a class='btn btn-primary btn-xs k-grid-delete' data-toggle='tooltip' data-placement='bottom' title='Eliminar'><span class='glyphicon glyphicon-trash'></span></a></div> # } #",
                        click: EliminarGiroHabilitacion
                    }],
                    title: "<div align=center>ACCIONES</div>",
                    width: "100px"
                }]
        });
    }


}

/*
$("#gridTipoInspecEmpCoordDSAirOpe").on("click", ".k-grid-UpdateTipoEmpAirOpe", function (e) {
    e.preventDefault();

    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
    console.log(dataItem.XTIPO_INSPECTOR_EMP_DS);

});
*/

function EditarGiroHabilitacion(e) {
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
    console.log(dataItem.XTIPO_INSPECTOR_EMP_DS);

    var url = '/TipoInspectorEmpCoordDS/EmpresaGiroAirOpe?Index=' + dataItem.XTIPO_INSPECTOR_EMP_DS;
    var divModal = $(this).attr('data-div');
    var divContenedor = $(this).attr('data-contenedor');

    var seccionModal = ".seccionModal2";
    var seccionContenedor = ".contenedor2";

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
            bloquoteModal();
        },
        success: function (data) {

            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
            desbloqObject();
            desbloqModal();

        }
    });

}

function EliminarGiroHabilitacion(e) {
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
    console.log(dataItem.XTIPO_INSPECTOR_EMP_DS);

    var T_GENM_TIPO_INSPECTOR_EMP_DS = {
        ID_TIPO_INSPECTOR_EMP: 0,
        ID_USUARIO_REG: null,
        FEC_REG: null,
        ID_USUARIO_ACT: null,
        FEC_ACT: null,
        XTIPO_INSPECTOR_EMP_DS: dataItem.XTIPO_INSPECTOR_EMP_DS

    }

    bootbox.confirm("¿Desea eliminar el registro seleccionado?", function (res) {
        if (res) {

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/TipoInspectorEmpCoordDS/EliminarEmpresaGiroAirOpe',
                type: 'POST',
                data: JSON.stringify({ obj_Tipo_Insp_Emp_DS: T_GENM_TIPO_INSPECTOR_EMP_DS }),
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorTipoInspectorEmpCoordiDS", "ulListaErrorTipoInspectorEmpCooridDS", data.errores);
                    } else {

                        $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').dataSource.read();
                        $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').refresh();

                    }

                    desbloqObject();
                    desbloqModal();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });

        }
    });

}