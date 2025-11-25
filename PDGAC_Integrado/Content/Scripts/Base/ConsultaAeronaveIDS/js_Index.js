$(document).ready(function () {


    cargarGridAeronaveIDS();

    $("#XID_PERSONA_JURIDICA").kendoDropDownList({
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
                if ($.trim($("#XID_PERSONA_JURIDICA").data("kendoDropDownList").value()) != 0 && $("#XID_PERSONA_JURIDICA").data("kendoDropDownList").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/ConsultaAeronaveIDS/ListaMatricula',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $.trim($("#XID_PERSONA_JURIDICA").data("kendoDropDownList").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorAeronave", "ulListaErrorAeronave", data.errores);
                            } else {
                                var l_Genm_Matricula = data.l_Matricula_Ids;
                                console.log(l_Genm_Matricula);
                                
                                var lMatricula = [];
                                var multiselectMatricula = $("#XMATRICULA").data("kendoDropDownList");
                                multiselectMatricula.setDataSource(lMatricula);
                                multiselectMatricula.value([]);
                                console.log(l_Genm_Matricula);
                                
                                lMatricula.push({
                                    value: "",
                                    text: ""
                                });

                                $.each(l_Genm_Matricula, function (index, value) {
                                    var oMatricula = {
                                        value: value.XMATRICULA,
                                        text: value.MATRICULA
                                    }
                                    lMatricula.push(oMatricula);
                                });
                                var multiselect = $("#XMATRICULA").data("kendoDropDownList");
                                multiselect.setDataSource(lMatricula);
                                multiselect.value([]);
                                
                                cargarGridAeronaveIDS();
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                }


            }
        }        
    });

    $("#XMATRICULA").kendoDropDownList({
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
        },
    });

    

    $("#btnBuscarInspeccionBase").click(function () {
        cargarGridAeronaveIDS();

    });

});


function cargarGridAeronaveIDS() {
    
    
    $("#gridBandejaAeronave").html('');
    var dataSourceAeronave = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: "POST",
                url: "/ConsultaAeronaveIDS/ListarAeronaveIDS",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objPersonaJuridica: $("#XID_PERSONA_JURIDICA").val(), objMatricula: $("#XMATRICULA").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_GENM_AERONAVE_IDS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    MATRICULA: { type: "string" }
                    
                }
            }
        },
        pageSize: 10,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridBandejaAeronave").kendoGrid({

        dataSource: dataSourceAeronave,
        scrollable: true,
        detailTemplate: '<div class="gridDetAeronave"></div>',
        detailInit: detailInit,
        columns: [
            {
                field: "MATRICULA",
                title: "MATRICULA",
                flex: 1
            }]
    }).data("kendoGrid");


}


function detailInit(e) {
    var dataSourceAeronaveDet = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: "POST",
                url: "/ConsultaAeronaveIDS/ListarDetalleAeronaveIDS",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objMatricula: e.data.MATRICULA });
            }
        },
        schema: {
            data: "l_T_GENM_DET_AERONAVE_IDS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_AERONAVE_IDS: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    NUMERO_SERIE: { type: "string" },
                    XFECHA_REGISTRO: { type: "string" },
                    NUMERO_EXPEDIENTE: { type: "string" }
                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });

    var detailRow = e.detailRow;
 
    detailRow.find(".gridDetAeronave").kendoGrid({

        dataSource: dataSourceAeronaveDet,
        scrollable: false,
        sortable: true,
        //selectable: true,
        //change: onChangeAsociadas,
        columns: [
            {
                field: "XID_AERONAVE_IDS",
                title: "ID_AERONAVE_IDS",
                hidden: true
            }, {
                field: "RAZON_SOCIAL",
                title: "RAZÓN SOCIAL"
            }, {
                field: "NUMERO_SERIE",
                title: "NUMERO SERIE",
                flex: 1
            }, {
                field: "XFECHA_REGISTRO",
                title: "FECHA REGISTRO",
                flex: 1
            }, {
                field: "NUMERO_EXPEDIENTE",
                title: "NUMERO EXPEDIENTE",
                flex: 1
            }, {
                template: "<div align=center>" +
                          "<a class='btn btn-primary btn-xs k-grid-Ids' data-toggle='tooltip' data-placement='bottom' title='Ver Registro Aeronave'><span class='glyphicon glyphicon-plane'></span></a> " +
                          "<a class='btn btn-primary btn-xs k-grid-Expediente' data-toggle='tooltip' data-placement='bottom' title='Ver Expediente'><span class='glyphicon glyphicon-list-alt'></span></a> " +
                          "</div>",
                title: "<div align=center>ACCIONES</div>",
                width: "100px"
            }/*{
                command: [{
                    name: "edit",
                    text: " ",
                    template: "<a class='btn btn-primary btn-xs k-grid-edit' data-toggle='tooltip' data-placement='bottom' title='Ver Registro Aeronave'><span class='glyphicon glyphicon-plane'></span></a>&nbsp;",
                    click: VerAeronave
                }, {
                    name: "ver",
                    text: " ",
                    template: "<a class='btn btn-primary btn-xs k-grid-Expediente' data-toggle='tooltip' data-placement='bottom' title='Ver Expediente'><span class='glyphicon glyphicon-list-alt'></span></a>",
                    click: VerExpediente
                }],
                title: "<div align=center>ACCIONES</div>",
                width: "180px"
            }*/]
    });


    detailRow.find(".gridDetAeronave").on("click", ".k-grid-Ids", function (e) {
        e.preventDefault();

        var grid = detailRow.find(".gridDetAeronave").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        var url = '/InfoDificultadServicio/Index?Index=' + dataItem.XID_AERONAVE_IDS;

        bloquoteObject();

        window.location = url;
    
    });

    detailRow.find(".gridDetAeronave").on("click", ".k-grid-Expediente", function (e) {
        e.preventDefault();

        var grid = detailRow.find(".gridDetAeronave").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        
        
        var url = '/ConsultaAeronaveIDS/Expediente?Index=' + dataItem.XID_AERONAVE_IDS;

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";
             

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteModal();
            },
            success: function (data) {
                desbloqModal();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            },
            error: function (xhr, ajaxOptions, thrownError) {
                console.log(xhr.status);
                console.log(xhr.responseText);
                console.log(thrownError);
            }
        });
        

    });

}


