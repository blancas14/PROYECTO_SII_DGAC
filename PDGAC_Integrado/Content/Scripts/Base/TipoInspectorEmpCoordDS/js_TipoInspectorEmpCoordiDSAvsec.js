$(document).ready(function () {

    $("#ID_ANIO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        open: function () {
            $("#ID_ANIO").data("kendoComboBox").value("");
            $("#ID_ANIO").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_MES").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        open: function () {
            $("#ID_MES").data("kendoComboBox").value("");
            $("#ID_MES").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XCIUDAD").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        open: function () {
            $("#XCIUDAD").data("kendoComboBox").value("");
            $("#XCIUDAD").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    var anio_actual = $("#txtAnioActual").val();
    $("#ID_ANIO").data("kendoComboBox").text(anio_actual);

    
    
    cargarGridConsultaBandejaEmpresa();

    
    $("#btnListaEmpresasAvsec").click(function () {
        if ($("#ID_ANIO").data("kendoComboBox").value() == null || $("#ID_ANIO").data("kendoComboBox").value() == "") {
            bootbox.alert("Debe seleccionar el año");
        }
        else if ($("#ID_MES").data("kendoComboBox").value() == null || $("#ID_MES").data("kendoComboBox").value() == "") {
            bootbox.alert("Debe seleccionar el mes");
        }
        else {
            if ($("#XCIUDAD").data("kendoComboBox").value() == null || $("#XCIUDAD").data("kendoComboBox").value() == "") {
                bootbox.alert("Debe seleccionar el lugar");
            } else {
                $('#HtmlWrap').data('kendoGrid').dataSource.read();
                $('#HtmlWrap').data('kendoGrid').refresh();
                $("#divGuardado").show();
                $("#FrmPlanVigilanciaAnualAvsec").show();
                
            }
        }
    });

    $("#btnGuardarCambiosAvsec").click(function () {
        SaveDatosGrillaAvsec();
    });

    
});




function cargarGridConsultaBandejaEmpresa() {
    $("#HtmlWrap").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/TipoInspectorEmpCoordDS/ConsultaAsociacionAvsec",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ XANIO: $("#ID_ANIO").data("kendoComboBox").value(), XMES: $("#ID_MES").data("kendoComboBox").value(), XCIUDAD: $('#XCIUDAD').data("kendoComboBox").value(), XINSPECTOR: $("#txtInspectorDS").val().trim() });
            }
        },
        batch: true,
        schema: {
            data: "l_T_Genm_PlanVigilancia_DS",
            type: 'json',
            model: {
                fields: {
                    XID_TIPO_INSPECTOR_EMP: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "string" },
                    XID_GIRO: { type: "string" },
                    XID_CIUDAD: { type: "string" },
                    XID_HABILITACION: { type: "string" },
                    XID_AERODROMO: { type: "string" },
                    XID_HELIPUERTO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" },                    
                    RAZON_SOCIAL: { editable: false, type: "string" }
                }
            }
        }//,
        //serverPaging: false,
        //serverFiltering: true,        
        //serverSorting: true
    });

    var grid = $("#HtmlWrap").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: false,
        filterable: true,
        columns: [             
             {
                 field: "RAZON_SOCIAL",
                 flex: 1,
                 title: "Razon Social",
                 filterable: { multi: true, search: true, search: true }
             }, {
                 field: "XID_TIPO_INSPECTOR_EMP",
                 hidden: true
             }, {
                 field: "XID_PERSONA_JURIDICA",
                 hidden: true
             }, {
                 field: "XID_GIRO",
                 hidden: true
             }, {
                 field: "XID_CIUDAD",
                 hidden: true
             }, {
                 field: "XID_HABILITACION",
                 hidden: true
             }, {
                 field: "XID_AERODROMO",
                 hidden: true
             }, {
                 field: "XID_HELIPUERTO",
                 hidden: true
             }, {
                 field: "FLG_ESTADO",
                 title: "ACTIVO? <input type='checkbox' onclick='checkAllCheck(this)' />",
                 template: "<input  type='checkbox' #= FLG_ESTADO ? checked='checked' : '' #  class='chkbx'/>",
                 width: 150,
                 filterable: { multi: true, dataSource: [{ FLG_ESTADO: true }, { FLG_ESTADO: false }] }
             }],
        editable: true
    }).data("kendoGrid");
       
    $("#HtmlWrap .k-grid-content").on("change", "input.chkbx", function (e) {
        var grid = $("#HtmlWrap").data("kendoGrid"),
            dataItem = grid.dataItem($(e.target).closest("tr"));

        dataItem.set("FLG_ESTADO", this.checked);
    });
   
   
   
}

function checkAllCheck(ele) {
    //console.log('11');
    var state = $(ele).is(':checked');
    var grid = $('#HtmlWrap').data('kendoGrid');
    $.each(grid.dataSource.view(), function () {
        if (this['FLG_ESTADO'] != state)
            this.dirty = true;
        this['FLG_ESTADO'] = state;
    });
    grid.refresh();
}




function validDatosGrillaAvsec() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#ID_ANIO").data("kendoComboBox").value() == null || $("#ID_ANIO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_ANIO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }
    if ($("#ID_MES").data("kendoComboBox").value() == null || $("#ID_MES").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_MES_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }
    if ($("#XCIUDAD").data("kendoComboBox").value() == null || $("#XCIUDAD").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XCIUDAD_listbox"]').parents("span").addClass("valError");
        objData.push({ "XCIUDAD": [{ ErrorMessage: "Debe seleccionar la ciudad" }] })
    }
    if (flg) {
        $("#divErrorTipoInspectorEmpAvsec").hide();
    }
    else {
        $("#divErrorTipoInspectorEmpAvsec").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipoInspectorEmpAvsec"></ul>');
        errorAddJS("divErrorTipoInspectorEmpAvsec", "ulListaErrorTipoInspectorEmpAvsec", objData)
    }

    return flg;
}

function SaveDatosGrillaAvsec() {
    if (validDatosGrillaAvsec()) { 
        var ListTipoInspecEmpCoordDS = [];
        var gridTipoInspecEmpCoordDS = $("#HtmlWrap").data("kendoGrid").dataSource.data();
        if (gridTipoInspecEmpCoordDS != null) {
            $.each(gridTipoInspecEmpCoordDS, function (index, item) {

                var TipoInspectorEmpCoordDS = {
                    XTIPO_INSPECTOR_EMP_DS: item.XID_TIPO_INSPECTOR_EMP,
                    XTIPO_INSPECTOR_DS: $("#txtIdInspectorEmpsDS").val().trim(),
                    XINSPECTOR: $("#txtInspectorDS").val().trim(),
                    XPERSONA_JURIDICA: item.XID_PERSONA_JURIDICA,
                    XID_GIRO: item.XID_GIRO,
                    XID_HABILITACION: item.XID_HABILITACION,
                    ID_MES: $("#ID_MES").data("kendoComboBox").value(),
                    XID_ANIO: $("#ID_ANIO").data("kendoComboBox").value(),
                    XID_CIUDAD: $("#XCIUDAD").data("kendoComboBox").value(),
                    FLG_ESTADO: item.FLG_ESTADO,
                    ID_USUARIO_REG: null,
                    FEC_REG: null,
                    ID_USUARIO_ACT: null,
                    FEC_ACT: null
                }

                ListTipoInspecEmpCoordDS.push(TipoInspectorEmpCoordDS);
            });
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",           
            url: '/TipoInspectorEmpCoordDS/SaveDatosGrillaAsosiacionAvsec',
            type: 'POST',
            data: JSON.stringify({ l_T_GenM_Tipo_Inspec_EmpCoord_DS: ListTipoInspecEmpCoordDS }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                //console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorTipoInspectorEmpAvsec", "ulListaErrorTipoInspectorEmpAvsec", data.errores);
                } else {
                    bootbox.alert('Se guardó la asociacion correctamente');
                    $("#contenedor").modal('hide');
                    cargarGridTipoInspectorEmpCoordDS();                    
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
            return false;
        });
    }
}