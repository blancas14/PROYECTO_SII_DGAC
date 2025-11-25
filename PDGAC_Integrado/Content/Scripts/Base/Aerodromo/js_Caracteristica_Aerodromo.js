$(document).ready(function () {

   // $("#XDEPARTAMENTO").toggleDisable();
   // $("#XPROVINCIA").toggleDisable();
    // $("#XDISTRITO").toggleDisable();

    

    $('#FLG_ESTADO').bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    var txtPeru = $("#txtPeru").val();


    
    //if ($("#XPAIS").val() == txtPeru)
    //{
        $("#XDEPARTAMENTO").toggleEnable();
        $("#XPROVINCIA").toggleEnable();
        $("#XDISTRITO").toggleEnable();
    //}

    $("#XPERSONAJURIDICA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TITULARIDAD").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_USO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XESTADO_AUTO_CERT").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TIPO_AERODROMO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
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
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });
    /*
    
    */

    $("#XPAIS").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    
        $.ajax({
            datatype: 'json',
            url: '/Aerodromo/datoCiudad',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                XPAIS: txtPeru
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorAerodromo", "ulListaErrorAerodromo", data.errores);
                } else {
                    var l_T_Genm_Ciudad = data.l_T_Genm_Ciudad;


                    var lCiudad = [];
                    var oProvincia = {
                        value: "",
                        text: ""
                    }
                    lCiudad.push(oProvincia);

                    $.each(l_T_Genm_Ciudad, function (index, value) {
                        var oProvincia = {
                            value: value.XCIUDAD,
                            text: value.DESCRIPCION
                        }
                        lCiudad.push(oProvincia);
                    });

                    var XCIUDAD = $("#XCIUDAD").data("kendoComboBox");

                    XCIUDAD.setDataSource(lCiudad);
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });



    

    $("#XPAIS").data("kendoComboBox").enable(false);
    

    $("#XDEPARTAMENTO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        select: onSelectProvincia,
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {

                if ($.trim($("#XDEPARTAMENTO").data("kendoComboBox").value()) != "" && $("#XDEPARTAMENTO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Aerodromo/datoProvincia',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XDEPARTAMENTO: $.trim($("#XDEPARTAMENTO").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorAerodromo", "ulListaErrorAerodromo", data.errores);
                            } else {
                                var l_GENM_PROVINCIA = data.l_GENM_PROVINCIA;
                                

                                var lProvincia = [];
                                $.each(l_GENM_PROVINCIA, function (index, value) {
                                    var oProvincia = {
                                        value: value.XPROVINCIA,
                                        text: value.DESCRIPCION
                                    }
                                    lProvincia.push(oProvincia);
                                });
                                $("#XPROVINCIA").data("kendoComboBox").value('');                                
                                $("#XDISTRITO").data("kendoComboBox").value('');
                                
                                
                                var multiselect = $("#XPROVINCIA").data("kendoComboBox");
                                console.log(lProvincia);
                                multiselect.setDataSource(lProvincia);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }

            }
        },
    });

    $("#XPROVINCIA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        select: onSelectDistrito,
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XPROVINCIA").data("kendoComboBox").value()) != "" && $("#XPROVINCIA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/Aerodromo/datoDistrito',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XPROVINCIA: $.trim($("#XPROVINCIA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorAerodromo", "ulListaErrorAerodromo", data.errores);
                            } else {
                                var l_GENM_DISTRITO = data.l_GENM_DISTRITO;
                                
                                var lDistrito = [];
                                $.each(l_GENM_DISTRITO, function (index, value) {
                                    var oDistrito = {
                                        value: value.XDISTRITO,
                                        text: value.DESCRIPCION
                                    }
                                    lDistrito.push(oDistrito);
                                });
                                $("#XDISTRITO").data("kendoComboBox").value('');
                                var multiselect = $("#XDISTRITO").data("kendoComboBox");
                                console.log(lDistrito);
                                multiselect.setDataSource(lDistrito);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }

            }
        },
    });

    $("#XDISTRITO").kendoComboBox({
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

    $("#CbxFile").click(function () {
        if ($(this).prop("checked") == true) {
            $("#div_file").show();
        } else {
            $("#div_file").hide();
        }
    });

});

var total = 0;
var ajaxGridImage = function () {
    var initialize = function () {
        var container = $("#divImage").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_FILE_AERODROMO", title: "XID_FILE_AERODROMO", hidden: true },
            { field: "XID_AERODROMO", title: "XID_AERODROMO", hidden: true },
            { field: "NOM_ARCHIVO", title: "NOMBRE", hidden: true },
            { field: "ARCHIVO_FOTO", title: "<div style='text-align:center;'><strong>FOTO</strong></div>", width: "170px", template: '<div align="center"><img title="#:DESCRIPCION #" class="customer-Aerodromo" src="/Upload/foto_Aerodromo?img=#:NOM_ARCHIVO#" width="100%"/></div>' },
            { field: "XFEC_REG", title: "FECHA", width: 90 },
            {
                field: "FLG_ESTADO",
                title: "VIGENTE?",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 85
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a  data-url='/Aerodromo/Carrusel?XID_AERODROMO=#:XID_AERODROMO# &Index= #:XID_FILE_AERODROMO#' class='btn btn-default btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='Editar'><span class='fa fa-pencil fa-x'></span> </a> " +
                            "<a target='_blank' href='/Upload/foto_Aerodromo?img=#:NOM_ARCHIVO#' class='btn btn-primary btn-sm' data-toggle='tooltip' data-placement='bottom' title='Descargar imagen'><span class='fa fa-download fa-x'></span> </a> " +
                            "</div>",
                width: 110
            }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/Aerodromo/ListarCarrusel",
                        type: "GET",
                        data: function () {
                            return {
                                DESCRIPCION: null,
                                XID_AERODROMO: $("#XAERODROMO").val()
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL"
                },
                requestStart: function () {
                    if (!total) kendo.ui.progress(grid, true);
                },
                requestEnd: function () {
                    if (!total) kendo.ui.progress(grid, false);
                },
                serverPaging: true
            },
            columns: columnOptions,
            //selectable: 'simple',
            //height: '220px',
            pageable: false
        };

        grid.kendoGrid(gridOptions);
    };

    var refresh = function () {
        var grid = $("#divImage>div");

        if (grid.length < 1) {
            return;
        }

        var records = grid.data("kendoGrid").dataSource;

        total = records.total();

        records.page(1);
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();


var _total = 0;
var ajaxGridFile = function () {
    var initialize = function () {
        var container = $("#divFileAerodromo").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_FILE_AERODROMO", title: "XID_FILE_AERODROMO", hidden: true },
            { field: "XID_AERODROMO", title: "XID_AERODROMO", hidden: true },
            { field: "NOM_ARCHIVO", title: "NOMBRE", hidden: true },
            { field: "ARCHIVO_FOTO", title: "<div style='text-align:center;'><strong>DOCUMENTO</strong></div>", width: "170px", template: '<div align="center"><span title="#:DESCRIPCION #" class="fa fa-file-o fa-x"></span><br><p class="texto-file">#:DESC_FILE #</p></div>' },
            { field: "XFEC_REG", title: "FECHA", width: 90 },
            {
                field: "FLG_ESTADO",
                title: "VIGENTE?",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 85
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a  data-url='/Aerodromo/FileAerodromo?XID_AERODROMO=#:XID_AERODROMO# &Index= #:XID_FILE_AERODROMO#' class='btn btn-default btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='Editar'><span class='fa fa-pencil fa-x'></span> </a> " +
                            "<a target='_blank' href='/Aerodromo/_DownloadFile?XID_FILE_AERODROMO=#:XID_FILE_AERODROMO#' class='btn btn-primary btn-sm' data-toggle='tooltip' data-placement='bottom' title='Descargar Dcumentación'><span class='fa fa-download fa-x'></span> </a> " +
                            "</div>",
                width: 110
            }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/Aerodromo/ListarFileAerodromo",
                        type: "GET",
                        data: function () {
                            return {
                                DESCRIPCION: null,
                                XID_AERODROMO: $("#XAERODROMO").val()
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL"
                },
                requestStart: function () {
                    if (!_total) kendo.ui.progress(grid, true);
                },
                requestEnd: function () {
                    if (!_total) kendo.ui.progress(grid, false);
                },
                serverPaging: true
            },
            columns: columnOptions,
            //selectable: 'simple',
            //height: '220px',
            pageable: false
        };

        grid.kendoGrid(gridOptions);
    };

    var refresh = function () {
        var grid = $("#divFileAerodromo>div");

        if (grid.length < 1) {
            return;
        }

        var records = grid.data("kendoGrid").dataSource;

        _total = records.total();

        records.page(1);
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();


function validDatosAerodromo() {

    debugger;

    if ($("#div_Servicio").data().kendoGrid.dataSource.length == 0) {
        bootbox.alert("Debe Indicar por lo menos un servicio");
    }

};

function validDatosServicio() {

    debugger;

    if ($("#div_AyudaVisual").data().kendoGrid.dataSource.length == 0) {
        bootbox.alert("Debe Indicar por lo menos un servicio");
    }

};

function validDatosAyudaVisual() {

    debugger;

    if ($("#div_AyudaVisual").data().kendoGrid.dataSource.length == 0) {
        bootbox.alert("Debe Indicar por lo menos un servicio");
    }

};


function validDatosAerodromo() {

    debugger;

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var txtPeru = $("#txtPeru").val()

    if ($.trim($("#XPAIS").data("kendoComboBox").value()) == txtPeru) {
        if ($("#XCIUDAD").data("kendoComboBox").value() == null || $("#XCIUDAD").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XCIUDAD_listbox"]').parents("span").addClass("valError");
            objData.push({ "XCIUDAD": [{ ErrorMessage: "Debe seleccionar la ciudad" }] })
        }
        if ($("#DESCRIPCION").val().trim() == "") {
            flg = false;
            objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar el nombre del Aereódromo" }] })
        }
        if ($("#XID_TIPO_AERODROMO").data("kendoComboBox").value() == null || $("#XID_TIPO_AERODROMO").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_TIPO_AERODROMO_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_TIPO_AERODROMO": [{ ErrorMessage: "Debe seleccionar el tipo de aeródromo" }] })
        }
        if ($("#OACI").val().trim() == "") {
            flg = false;
            objData.push({ "OACI": [{ ErrorMessage: "Debe ingresar el código OACI" }] })
        }
        //if ($("#IATA").val().trim() == "") {
        //    flg = false;
        //    objData.push({ "IATA": [{ ErrorMessage: "Debe ingresar el código IATA" }] })
        //}
        if ($("#XPAIS").data("kendoComboBox").value() == null || $("#XPAIS").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XPAIS_listbox"]').parents("span").addClass("valError");
            objData.push({ "XPAIS": [{ ErrorMessage: "Debe seleccionar el país" }] })
        }
        if ($("#XDEPARTAMENTO").data("kendoComboBox").value() == null || $("#XDEPARTAMENTO").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("valError");
            objData.push({ "XDEPARTAMENTO": [{ ErrorMessage: "Debe seleccionar el departamento" }] })
        }
        if ($("#XPROVINCIA").data("kendoComboBox").value() == null || $("#XPROVINCIA").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XPROVINCIA_listbox"]').parents("span").addClass("valError");
            objData.push({ "XPROVINCIA": [{ ErrorMessage: "Debe seleccionar la provincia" }] })
        }
        if ($("#XDISTRITO").data("kendoComboBox").value() == null || $("#XDISTRITO").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("valError");
            objData.push({ "XDISTRITO": [{ ErrorMessage: "Debe seleccionar el distrito" }] })
        }

        if ($("input[name='LAT_ORIENTACION']:checked").val() == null) {
            flg = false;
            objData.push({ "LAT_ORIENTACION": [{ ErrorMessage: "Debe seleccionar la latitud" }] })
        }

        if ($("#LAT_GRADO").val().trim() == "") {
            flg = false;
            objData.push({ "LAT_GRADO": [{ ErrorMessage: "Latitud - Debe ingresar los grados" }] })
        }
        if ($("#LAT_MIN").val().trim() == "") {
            flg = false;
            objData.push({ "LAT_MIN": [{ ErrorMessage: "Latitud - Debe ingresar los minutos" }] })
        }
        if ($("#LAT_SEG").val().trim() == "") {
            flg = false;
            objData.push({ "LAT_SEG": [{ ErrorMessage: "Latitud - Debe ingresar los segundos" }] })
        }

        if ($("input[name='LONG_ORIENTACION']:checked").val() == null) {
            flg = false;
            objData.push({ "LONG_ORIENTACION": [{ ErrorMessage: "Debe seleccionar la longitud" }] })
        }

        if ($("#LONG_GRADO").val().trim() == "") {
            flg = false;
            objData.push({ "LONG_GRADO": [{ ErrorMessage: "Longitud - Debe ingresar los grados" }] })
        }
        if ($("#LONG_MIN").val().trim() == "") {
            flg = false;
            objData.push({ "LONG_MIN": [{ ErrorMessage: "Longitud - Debe ingresar los minutos" }] })
        }
        if ($("#LONG_SEG").val().trim() == "") {
            flg = false;
            objData.push({ "LONG_SEG": [{ ErrorMessage: "Longitud - Debe ingresar los segundos" }] })
        }

        if ($("#DESC_ELEVACION").val().trim() == "") {
            flg = false;
            objData.push({ "DESC_ELEVACION": [{ ErrorMessage: "Debe indicar la elevación" }] })
        }
        if ($("#DESC_TEMPERATURA").val().trim() == "") {
            flg = false;
            objData.push({ "DESC_TEMPERATURA": [{ ErrorMessage: "Debe indicar la temperatura" }] })
        }
        if ($("#DESC_HORAS_FUNC").val().trim() == "") {
            flg = false;
            objData.push({ "DESC_HORAS_FUNC": [{ ErrorMessage: "Debe indicar las horas" }] })
        }
        /*
        if ($("#DESC_PLAT_SUPERFICIE").val().trim() == "") {
            flg = false;
            objData.push({ "DESC_PLAT_SUPERFICIE": [{ ErrorMessage: "Debe indicar la superficie de la plataforma" }] })
        }
        if ($("#DESC_PLAT_RESISTENCIA").val().trim() == "") {
            flg = false;
            objData.push({ "DESC_PLAT_RESISTENCIA": [{ ErrorMessage: "Debe indicar la resistencia de la plataforma" }] })
        }
        if ($("#DESC_RODAJE_ANCHURA").val().trim() == "") {
            flg = false;
            objData.push({ "DESC_RODAJE_ANCHURA": [{ ErrorMessage: "Debe indicar la anchura de las calles de rodaje" }] })
        }
        if ($("#DESC_RODAJE_SUPERFICIE").val().trim() == "") {
            flg = false;
            objData.push({ "DESC_RODAJE_SUPERFICIE": [{ ErrorMessage: "Debe indicar la superficie de las calles de rodaje" }] })
        }
        if ($("#DESC_RODAJE_RESISTENCIA").val().trim() == "") {
            flg = false;
            objData.push({ "DESC_RODAJE_RESISTENCIA": [{ ErrorMessage: "Debe indicar la resistencia de las calles de rodaje" }] })
        }
        */
        /*
        if ($("#DESC_COOR_AREA_HELICOP").val().trim() == "") {
            flg = false;
            objData.push({ "DESC_COOR_AREA_HELICOP": [{ ErrorMessage: "Debe indicar las coordenadas del area de aterrizaje de helicopteros" }] })
        }
        if ($("#DESC_ELEV_AREA_HELICOP").val().trim() == "") {
            flg = false;
            objData.push({ "DESC_ELEV_AREA_HELICOP": [{ ErrorMessage: "Debe indicar la elevación del area de aterrizaje de helicopteros" }] })
        }
        if ($("#DESC_DIMEN_AREA_HELICOP").val().trim() == "") {
            flg = false;
            objData.push({ "DESC_DIMEN_AREA_HELICOP": [{ ErrorMessage: "Debe indicar las dimensiones del area de aterrizaje de helicopteros" }] })
        }
        */
        if (flg) {
            $("#divErrorAerodromo").hide();
        }
        else {
            $("#divErrorAerodromo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAerodromo"></ul>');
            errorAddJS("divErrorAerodromo", "ulListaErrorAerodromo", objData)
        }

    } else {
        if ($("#XCIUDAD").data("kendoComboBox").value() == null || $("#XCIUDAD").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XCIUDAD_listbox"]').parents("span").addClass("valError");
            objData.push({ "XCIUDAD": [{ ErrorMessage: "Debe seleccionar la ciudad" }] })
        }
        if ($("#DESCRIPCION").val().trim() == "") {
            flg = false;
            objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar el nombre del Aereódromo" }] })
        }
        if ($("#OACI").val().trim() == "") {
            flg = false;
            objData.push({ "OACI": [{ ErrorMessage: "Debe ingresar el código OACI" }] })
        }
        if ($("#IATA").val().trim() == "") {
            flg = false;
            objData.push({ "IATA": [{ ErrorMessage: "Debe ingresar el código IATA" }] })
        }
        if ($("#XPAIS").data("kendoComboBox").value() == null || $("#XPAIS").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XPAIS_listbox"]').parents("span").addClass("valError");
            objData.push({ "XPAIS": [{ ErrorMessage: "Debe seleccionar el país" }] })
        }
        if (flg) {
            $("#divErrorAerodromo").hide();
        }
        else {
            $("#divErrorAerodromo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAerodromo"></ul>');
            errorAddJS("divErrorAerodromo", "ulListaErrorAerodromo", objData)
        }
    }

    
    return flg;
}



function onSelectProvincia(e) {
    var dataItem = this.dataItem(e.item);
    //console.log(dataItem);

    if (dataItem.value != "" && dataItem.value != null) {
        $.ajax({
            datatype: 'json',
            url: '/Aerodromo/datoProvincia',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                XDEPARTAMENTO: dataItem.value
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorAerodromo", "ulListaErrorAerodromo", data.errores);
                } else {
                    var l_GENM_PROVINCIA = data.l_GENM_PROVINCIA;

                    var lProvincia = [];
                    $.each(l_GENM_PROVINCIA, function (index, value) {
                        var oProvincia = {
                            value: value.XPROVINCIA,
                            text: value.DESCRIPCION
                        }
                        lProvincia.push(oProvincia);
                    });
                    $("#XPROVINCIA").data("kendoComboBox").value('');
                    $("#XDISTRITO").data("kendoComboBox").value('');

                    var multiselect = $("#XPROVINCIA").data("kendoComboBox");
                    console.log(lProvincia);
                    multiselect.setDataSource(lProvincia);
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }

}


function onSelectDistrito(e) {
    var dataItem = this.dataItem(e.item);
    //console.log(dataItem);

    if (dataItem.value != "" && dataItem.value != null) {
        $.ajax({
            datatype: 'json',
            url: '/Aerodromo/datoDistrito',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                XPROVINCIA: dataItem.value
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorAerodromo", "ulListaErrorAerodromo", data.errores);
                } else {
                    var l_GENM_DISTRITO = data.l_GENM_DISTRITO;

                    var lDistrito = [];
                    $.each(l_GENM_DISTRITO, function (index, value) {
                        var oDistrito = {
                            value: value.XDISTRITO,
                            text: value.DESCRIPCION
                        }
                        lDistrito.push(oDistrito);
                    });
                    $("#XDISTRITO").data("kendoComboBox").value('');

                    var multiselect = $("#XDISTRITO").data("kendoComboBox");
                    console.log(lDistrito);
                    multiselect.setDataSource(lDistrito);
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


    }

}

function getUrlParameter(name) {
    var url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");
    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}

$(function () {

    ajaxGridImage.Initialize();
    ajaxGridFile.Initialize();

    ajaxGridAyuda.Initialize();

    if ($("#FEC_VENCIMIENTO").data("kendoDatePicker").value() == null)
        $("#FEC_VENCIMIENTO").data("kendoDatePicker").value('');
    if ($("#FEC_RD").data("kendoDatePicker").value()==null)
        $("#FEC_RD").data("kendoDatePicker").value('');
    if ($("#FEC_INICIO").data("kendoDatePicker").value() == null)
        $("#FEC_INICIO").data("kendoDatePicker").value('');

    $('a[data-toggle="tab"]').on('click', function () {
        if ($.trim($("#XAERODROMO").val()) == '' && $(this).parent('li').hasClass('disabled'))
        {
            return false;
        };
    });

    if (getUrlParameter('success') == '1') {
        addKendoMessage("success", "successTemplate", "SII-DGAC", "Se procesaron sus cambios exitosamente");
    }


    var data = [];

    if ($.trim($("#XAERODROMO").val()).length > 0){
        $.getJSON("/Aerodromo/ListarAerodromoPista?XAERODROMO=" + $.trim($("#XAERODROMO").val()), function (data) {

            var VarFnAerodromoPistas = new FnAerodromoPistas();
            VarFnAerodromoPistas.Ini({
                grid: 'div_pistas',
                data: data.l_GENM_PISTA_CARACTERISTICA
            });
            VarFnAerodromoPistas.LoadGrid();
        });

        /**/

        $.getJSON("/Aerodromo/ListarAerodromoDistancia?XAERODROMO=" + $.trim($("#XAERODROMO").val()), function (data) {

            var VarFnAerodromoDistancia = new FnAerodromoDistancia();
            VarFnAerodromoDistancia.Ini({
                grid: 'div_distancias',
                data: data.l_GENM_PISTA_DISTANCIA
            });
            VarFnAerodromoDistancia.LoadGrid();
        });

        /**/

        $.getJSON("/Aerodromo/ListarAerodromoAyuda?XAERODROMO=" + $.trim($("#XAERODROMO").val()), function (data) {

            var VarFnAerodromoRadioAyuda = new FnAerodromoRadioAyuda();
            VarFnAerodromoRadioAyuda.Ini({
                grid: 'div_RadioAyuda',
                data: data.l_GENM_RADIOAYUDA_NAV
            });
            VarFnAerodromoRadioAyuda.LoadGrid();
        });

        /**/

        $.getJSON("/Aerodromo/ListarServicioAyuda?XAERODROMO=" + $.trim($("#XAERODROMO").val() + "&Tipo=1"), function (data) {

            var VarFnAerodromoServicios = new FnAerodromoServicios();
            VarFnAerodromoServicios.Ini({
                grid: 'div_Servicio',
                data: data.l_GENM_TIPO_SERVICIO_AYUDA
            });
            VarFnAerodromoServicios.LoadGrid();
        });

        /**/
        
        $.getJSON("/Aerodromo/ListarAerodromoPlataforma?XAERODROMO=" + $.trim($("#XAERODROMO").val() ), function (data) {

            var VarFnAerodromoPlataforma = new FnAerodromoPlataforma();
            VarFnAerodromoPlataforma.Ini({
                grid: 'div_Plataforma',
                data: data.l_GEND_PLATAFORMA_AERODROMO
            });
            VarFnAerodromoPlataforma.LoadGrid();
        });

        $.getJSON("/Aerodromo/ListarAerodromoRodaje?XAERODROMO=" + $.trim($("#XAERODROMO").val() ), function (data) {

            var VarFnAerodromoRodaje = new FnAerodromoRodaje();
            VarFnAerodromoRodaje.Ini({
                grid: 'div_Rodaje',
                data: data.l_GEND_CALLE_AERODROMO
            });
            VarFnAerodromoRodaje.LoadGrid();
        });

        $.getJSON("/Aerodromo/ListarAerodromoLuz?XAERODROMO=" + $.trim($("#XAERODROMO").val()), function (data) {

            var VarFnAerodromoLuzAprox = new FnAerodromoLuzAprox();
            VarFnAerodromoLuzAprox.Ini({
                grid: 'div_Luz',
                data: data.l_GEND_LUZ_APROX_AERODROMO
            });
            VarFnAerodromoLuzAprox.LoadGrid();
        });


        /*PRUEBA*/
        /*
        var VarFnDatoPrueba = new FnDatoPrueba();
        VarFnDatoPrueba.Ini({
            grid: 'div_prueba',
            data: data
        });
        VarFnDatoPrueba.LoadGrid();
        */
        /**/
        
    } 
    else {
        var VarFnAerodromoPistas = new FnAerodromoPistas();
        VarFnAerodromoPistas.Ini({
            grid: 'div_pistas',
            data: data
        });
        VarFnAerodromoPistas.LoadGrid();

        /**/

        var VarFnAerodromoDistancia = new FnAerodromoDistancia();
        VarFnAerodromoDistancia.Ini({
            grid: 'div_distancias',
            data: data
        });
        VarFnAerodromoDistancia.LoadGrid();

        /**/

        var VarFnAerodromoRadioAyuda = new FnAerodromoRadioAyuda();
        VarFnAerodromoRadioAyuda.Ini({
            grid: 'div_RadioAyuda',
            data: data
        });
        VarFnAerodromoRadioAyuda.LoadGrid();

        /**/

        var VarFnAerodromoServicios = new FnAerodromoServicios();
        VarFnAerodromoServicios.Ini({
            grid: 'div_Servicio',
            data: data
        });
        VarFnAerodromoServicios.LoadGrid();

        /**/
        
        var VarFnAerodromoPlataforma = new FnAerodromoPlataforma();
        VarFnAerodromoPlataforma.Ini({
            grid: 'div_Plataforma',
            data: data
        });
        VarFnAerodromoPlataforma.LoadGrid();

        var VarFnAerodromoRodaje = new FnAerodromoRodaje();
        VarFnAerodromoRodaje.Ini({
            grid: 'div_Rodaje',
            data: data
        });
        VarFnAerodromoRodaje.LoadGrid();

        var VarFnAerodromoLuzAprox = new FnAerodromoLuzAprox();
        VarFnAerodromoLuzAprox.Ini({
            grid: 'div_Luz',
            data: data
        });
        VarFnAerodromoLuzAprox.LoadGrid();
        
    }

    $("#btnRegistrarAerodromo").bind("click", function () {


        if (validDatosAerodromo()) {


            var T_MAE_AERODROMO = {
                ID_AERODROMO: 0,
                ID_PAIS: 0,
                ID_CIUDAD: 0,
                ID_DEPARTAMENTO: 0,
                ID_PROVINCIA: 0,
                ID_DISTRITO: 0,
                DESCRIPCION: $("#DESCRIPCION").val().trim(),
                OACI: $("#OACI").val().trim(),
                IATA: $("#IATA").val().trim(),
                XPAIS: $("#XPAIS").data("kendoComboBox").value(),
                XCIUDAD: $("#XCIUDAD").data("kendoComboBox").value(),
                XDEPARTAMENTO: $("#XDEPARTAMENTO").data("kendoComboBox").value(),
                XPROVINCIA: $("#XPROVINCIA").data("kendoComboBox").value(),
                XDISTRITO: $("#XDISTRITO").data("kendoComboBox").value(),
                FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,

                XTIPOAERODROMO: $("#XID_TIPO_AERODROMO").data("kendoComboBox").value(),

                LAT_ORIENTACION: $("input[name='LAT_ORIENTACION']:checked").val(),
                LAT_GRADO: $("#LAT_GRADO").val().trim(),
                LAT_MIN: $("#LAT_MIN").val().trim(),
                LAT_SEG: $("#LAT_SEG").val().trim(),

                LONG_ORIENTACION: $("input[name='LONG_ORIENTACION']:checked").val(),
                LONG_GRADO: $("#LONG_GRADO").val().trim(),
                LONG_MIN: $("#LONG_MIN").val().trim(),
                LONG_SEG: $("#LONG_SEG").val().trim(),

                DESC_ELEVACION: $("#DESC_ELEVACION").val().trim(),
                DESC_TEMPERATURA: $("#DESC_TEMPERATURA").val().trim(),
                DESC_HORAS_FUNC: $("#DESC_HORAS_FUNC").val().trim(),
                /*
                DESC_PLAT_SUPERFICIE: $("#DESC_PLAT_SUPERFICIE").val().trim(),

                DESC_PLAT_RESISTENCIA: $("#DESC_PLAT_RESISTENCIA").val().trim(),
                DESC_RODAJE_ANCHURA: $("#DESC_RODAJE_ANCHURA").val().trim(),
                DESC_RODAJE_SUPERFICIE: $("#DESC_RODAJE_SUPERFICIE").val().trim(),
                DESC_RODAJE_RESISTENCIA: $("#DESC_RODAJE_RESISTENCIA").val().trim(),
                */
                DESC_COOR_AREA_HELICOP: $("#DESC_COOR_AREA_HELICOP").val().trim(),
                DESC_ELEV_AREA_HELICOP: $("#DESC_ELEV_AREA_HELICOP").val().trim(),
                DESC_DIMEN_AREA_HELICOP: $("#DESC_DIMEN_AREA_HELICOP").val().trim(),

                ID_USUARIO_REG: null,
                FEC_REG: null,
                ID_USUARIO_ACT: null,
                FEC_ACT: null,
                XAERODROMO: $("#XAERODROMO").val().trim()

            }

            //CARACTERISTICAS FISICAS - PISTAS
            var lpista = [];
            $.each($("#div_pistas").data().kendoGrid.dataSource.view(), function (key, value) {
                lpista.push({
                    NR_RWY: value.NR_RWY,
                    BRG_GEO_MAG: value.BRG_GEO_MAG,
                    DIMEN_RWY: value.DIMEN_RWY,
                    RESIS_PCN_SFC: value.RESIS_PCN_SFC,
                    COORDENADAS: value.COORDENADAS,
                    ELEVACION: value.ELEVACION
                });
            });

            //CARACTERISTICAS FISICAS - DISTANCIAS PISTAS
            var ldistancia = [];
            $.each($("#div_distancias").data().kendoGrid.dataSource.view(), function (key, value) {
                ldistancia.push({
                    RWY: value.RWY,
                    TORA: value.TORA,
                    TODA: value.TODA,
                    ASDA: value.ASDA,
                    LDA: value.LDA,
                    OBSERVACIONES: value.OBSERVACIONES
                });
            });

            //CARACTERISTICAS FISICAS - RADIOAYUDA
            var layuda = [];
            $.each($("#div_RadioAyuda").data().kendoGrid.dataSource.view(), function (key, value) {
                layuda.push({
                    VAR: value.VAR,
                    ID: value.ID,
                    FRECUENCIA: value.FRECUENCIA,
                    HORAS_FUNC: value.HORAS_FUNC,
                    COORDENADAS: value.COORDENADAS,
                    ELEVACION: value.ELEVACION,
                    OBSERVACIONES: value.OBSERVACIONES
                });
            });

            var lPlataforma = [];
            $.each($("#div_Plataforma").data().kendoGrid.dataSource.view(), function (key, value) {
                lPlataforma.push({
                    DESC_SUPERFICIE: value.DESC_SUPERFICIE,
                    DESC_RESISTENCIA: value.DESC_RESISTENCIA
                });
            });

            var lRodaje = [];
            $.each($("#div_Rodaje").data().kendoGrid.dataSource.view(), function (key, value) {
                lRodaje.push({
                    NR_TWY: value.NR_TWY,
                    DESC_ANCHURA: value.DESC_ANCHURA,
                    DESC_SUPERFICIE: value.DESC_SUPERFICIE,
                    DESC_RESISTENCIA: value.DESC_RESISTENCIA
                });
            });

            var lSeccion = [];
            $(".cls-seccion").each(function (e) {

                var ident = $(this).attr('data-identificador')
                
                var dataSeccion = {
                    ID_SECCION_AERODROMO: ident,
                    OBSERVACION: $(this).val(),
                }

                lSeccion.push(dataSeccion);
            });
            console.log(lSeccion);
            
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/Aerodromo/SaveAerodromoNAC',
                type: 'POST',
                data: JSON.stringify({
                    objAerodromo: T_MAE_AERODROMO,
                    lpista: lpista,
                    ldistancia: ldistancia,
                    layuda: layuda,
                    lPlataforma: lPlataforma,
                    lRodaje: lRodaje,
                    lSeccion: lSeccion
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorAerodromo", "ulListaErrorAerodromo", data.errores);
                    } else {

                        $(location).attr("href", data.url);

                        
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


    $("#btnServicio").bind("click", function () {
        //if (validDatosServicio()) {

            //SERVICIO
            var lServicio = [];
            $.each($("#div_Servicio").data().kendoGrid.dataSource.view(), function (key, value) {
                lServicio.push({
                    DESCRIPCION: value.DESCRIPCION
                });
            });

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/Aerodromo/SaveServicioAyudaNAC',
                type: 'POST',
                data: JSON.stringify({
                    XAERODROMO: $("#XAERODROMO").val().trim(),
                    lServicio: lServicio,
                    Tipo: '1'
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorServicio", "ulListaErrorServicio", data.errores);
                    } else {
                        $(location).attr("href", data.url);
                    }

                    desbloqObject();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });

        //}
    });

    $('body').on("click", "#btnSaveLuzAprox", function () {
        debugger;
        //LUZ DE APROXIMACION
        var lLuzAprox = [];
        $.each($("#div_Luz").data().kendoGrid.dataSource.view(), function (key, value) {
            lLuzAprox.push({
                DESC_RWY: value.DESC_RWY,
                DESC_TIPO: value.DESC_TIPO,
                DESC_COLOR: value.DESC_COLOR,
                DESC_PAPI: value.DESC_PAPI,
                DESC_LEN_LGT_TDZ: value.DESC_LEN_LGT_TDZ,
                LONG_E_E: value.LONG_E_E,
                LONG_ORDE: value.LONG_ORDE,
                DESC_COLOR_WBAR: value.DESC_COLOR_WBAR,
                DESC_LEN_SWY: value.DESC_LEN_SWY,
                OBSERVACION: value.OBSERVACION
            });
        });

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Aerodromo/SaveLuzAprox',
            type: 'POST',
            data: JSON.stringify({
                XAERODROMO: $("#XAERODROMO").val().trim(),
                lLuzAprox: lLuzAprox,
                Tipo: '1'
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorLuz", "ulListaErrorLuz", data.errores);
                } else {
                    $(location).attr("href", data.url);
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    });

    /*
    $("#btnAyudaVisual").bind("click", function () {
        //if (validDatosAyudaVisual()) {

            //SERVICIO
            var lServicio = [];
            $.each($("#div_AyudaVisual").data().kendoGrid.dataSource.view(), function (key, value) {
                lServicio.push({
                    DESCRIPCION: value.DESCRIPCION
                });
            });

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/Aerodromo/SaveServicioAyudaNAC',
                type: 'POST',
                data: JSON.stringify({
                    XAERODROMO: $("#XAERODROMO").val().trim(),
                    lServicio: lServicio,
                    Tipo: '2'
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorAyuda", "ulListaErrorAyuda", data.errores);
                    } else {
                        $(location).attr("href", data.url);
                    }

                    desbloqObject();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });

        //}
    });

    */

    /*SAVE OPERADOR*/

    $("#OPERADOR").submit(function (e) {

        var formData = new FormData(document.getElementById("OPERADOR"));

        formData.append("XID_AERODROMO", $("#XAERODROMO").val());
        formData.append("XID_PERSONA_JURIDICA", $("#XPERSONAJURIDICA").data("kendoComboBox").value());
        formData.append("XID_TITULARIDAD", $("#XID_TITULARIDAD").data("kendoComboBox").value());
        formData.append("XID_USO", $("#XID_USO").data("kendoComboBox").value());
        formData.append("XID_ESTADO_AUTO_CERT", $("#XESTADO_AUTO_CERT").data("kendoComboBox").value());
        formData.append("FEC_INICIO", $("#FEC_INICIO").val());
        formData.append("FEC_VENCIMIENTO", $("#FEC_VENCIMIENTO").val());
        formData.append("FEC_RD", $("#FEC_RD").val());
        formData.append("RD", $("#RD").val());
        formData.append("OBSERVACION", $("#OBSERVACION").val());

        var totalFile = document.getElementById("ARCHIVO_AERODROMO").files.length;

        for (var i = 0; i < totalFile; i++) {
            var file = document.getElementById("ARCHIVO_AERODROMO").files[i];
            formData.append("ARCHIVO_AERODROMO", file);
        }


        e.preventDefault();

        $.ajax({
            type: 'POST',
            url: "/Aerodromo/SaveOperadorAerodromo",
            data: formData,
            dataType: "json",
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divErrorOperador", "ulListaErrorOperador", data.errores);
                } else {
                    $(location).attr("href", data.url);
                }
                desbloqObject();
            }
        });
    });


});


