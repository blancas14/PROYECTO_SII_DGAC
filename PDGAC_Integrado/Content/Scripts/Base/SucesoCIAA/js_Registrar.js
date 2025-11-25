$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $(".kDropDownList").css("width", "100%").kendoDropDownList();

    $(".kComboBox").css("width", "100%").kendoComboBox({
        filter: "contains"
    });

    $("#XIDS_CATEGORIA_SUCESO").css("width", "100%").kendoMultiSelect({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TAXONOMIA_SUCESO",
        placeholder: "-- SELECCIONE --",
        itemTemplate: '<div class="categoria-list">' +
                '<h5 class="fw-semibold">#: data.DESCRIPCION.split("|")[0] #</h5>' +
                '<p class="small">#: data.DESCRIPCION.split("|")[1] #</p>' +
            '</div>',
        tagTemplate: '#: data.DESCRIPCION.split(" |")[0] #'
    });

    $(".kDatePicker").css("width", "100%").kendoDatePicker();

    $(".kMaskedTextBox").css("width", "100%").kendoMaskedTextBox({
        mask: "00:00"
    });

    /**
     * LUGAR/FECHA/HORA DONDE Y CUANDO OCURRIO EL SUCESO
     */

    $("#XID_DEPARTAMENTO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_DEPARTAMENTO",
        filter: "contains",
        change: function () {
            var optProvincia = [{
                XID_PROVINCIA: "",
                DESCRIPCION: ""
            }];
            var select = $("#XID_PROVINCIA").data("kendoComboBox");
            select.setDataSource(optProvincia);
            select.value([]);

            var optDistrito = [{
                XID_DISTRITO: "",
                DESCRIPCION: ""
            }];
            var select = $("#XID_DISTRITO").data("kendoComboBox");
            select.setDataSource(optDistrito);
            select.value([]);
        },
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/SucesoCIAA/AjaxGetProvincias",
                data: {
                    XID_DEPARTAMENTO: dataItem.XID_DEPARTAMENTO
                },
                success: function (data) {
                    var options = [{
                        XID_PROVINCIA: "",
                        DESCRIPCION: ""
                    }];
                    $.each(data.Provincias, function (i, item) {
                        var option = {
                            XID_PROVINCIA: item.XPROVINCIA,
                            DESCRIPCION: item.DESCRIPCION
                        }
                        options.push(option)
                    });
                    var select = $("#XID_PROVINCIA").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);
                }   
            });
        }
    });

    $("#XID_PROVINCIA").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_PROVINCIA",
        filter: "contains",
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/SucesoCIAA/AjaxGetDistritos",
                data: {
                    XID_PROVINCIA: dataItem.XID_PROVINCIA
                },
                success: function (data) {
                    var options = [{
                        XID_DISTRITO: "",
                        DESCRIPCION: ""
                    }];
                    $.each(data.Distritos, function (i, item) {
                        var option = {
                            XID_DISTRITO: item.XDISTRITO,
                            DESCRIPCION: item.DESCRIPCION
                        }
                        options.push(option)
                    });

                    var select = $("#XID_DISTRITO").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);
                }
            });
        }
    });

    $("#XID_DISTRITO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_DISTRITO",
        filter: "contains"
    });

    /**
     * DATOS DE LA AERONAVE
     */

    $("#btnSelMatricula").click(function (e) {
        var matricula = $("#MATRICULA").val();

        if (!matricula) {
            divErrMatricula("Ingrese una matrícula válida.", "text-danger");
            return;
        }

        enableEditAeronave();

        $("#btnAddMatricula").prop("disabled", false);

        $.ajax({
            dataType: "json",
            url: "/SucesoCIAA/AjaxGetAeronave",
            data: {
                MATRICULA: matricula
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    enableTxtAeronave();
                    $("#MATRICULA").val(matricula);
                    $("#MATRICULA").prop("disabled", true);
                    divErrMatricula("La matrícula no pertenece al parque aéreo de la DGAC.", "text-danger");
                    desbloqObject();
                    return;
                }

                disableTxtAeronave();

                $("#MATRICULA").val(data.Aeronave.MATRICULA);
                $("#FABRICANTE").val(data.Aeronave.FABRICANTE);
                $("#MODELO").val(data.Aeronave.MODELO);
                $("#NUMERO_SERIE").val(data.Aeronave.NUMERO_SERIE);
                $("#FECHA_FABRICACION").val(data.Aeronave.FECHA_FABRICACION);
                $("#PESO_AERONAVE").val(data.Aeronave.PESO_AERONAVE);
                $("#PROPIETARIO_AERONAVE").data("kendoComboBox").value(data.Aeronave.PROPIETARIO_AERONAVE);
                $("#EXPLOTADOR_ARRENDADOR").data("kendoComboBox").value(data.Aeronave.EXPLOTADOR_ARRENDADOR);

                if (!data.Aeronave.FABRICANTE) $("#FABRICANTE").prop("disabled", false);
                if (!data.Aeronave.MODELO) $("#MODELO").prop("disabled", false);
                if (!data.Aeronave.NUMERO_SERIE) $("#NUMERO_SERIE").prop("disabled", false);
                if (!data.Aeronave.FECHA_FABRICACION) $("#FECHA_FABRICACION").prop("disabled", false);
                if (!data.Aeronave.PESO_AERONAVE) $("#PESO_AERONAVE").prop("disabled", false);
                if (!data.Aeronave.PROPIETARIO_AERONAVE) $("#PROPIETARIO_AERONAVE").data("kendoComboBox").enable();
                if (!data.Aeronave.EXPLOTADOR_ARRENDADOR) $("#EXPLOTADOR_ARRENDADOR").data("kendoComboBox").enable();

                divErrMatricula("La matrícula pertenece al parque aéreo de la DGAC.", "text-success");
                desbloqObject();
            }
        });
    });

    $("#btnEditMatricula").click(function (e) {
        $("#btnEditMatricula").hide();
        $("#btnSelMatricula").show();

        clearTxtAeronave();
        disableTxtAeronave();

        divErrMatricula("");

        $("#MATRICULA").prop("disabled", false);

        $("#btnAddMatricula").prop("disabled", true);
    });

    $("#gridMatricula").kendoGrid({
        columns: [
            { field: "XID_AERONAVE_SUCESO_AEREO" },
            { field: "MATRICULA" },
            { field: "FABRICANTE" },
            { field: "MODELO" },
            { field: "NUMERO_SERIE" },
            { field: "FECHA_FABRICACION" },
            { field: "PESO_AERONAVE" },
            { field: "PROPIETARIO_AERONAVE" },
            { field: "EXPLOTADOR_ARRENDADOR" },
            {
                template: '<button type="button" class="btn btn-danger" onclick="deleteMatricula(\'#: MATRICULA #\')"><i class="fa fa-trash"></i></button>'
            }
        ],
    });

    $("#gridMatricula").data("kendoGrid").hideColumn("XID_AERONAVE_SUCESO_AEREO");

    $("#btnAddMatricula").click(function (e) {
        var grid = $("#gridMatricula").data("kendoGrid");
        if (grid) {
            var dataSource = grid.dataSource;
            var data = dataSource.data();

            var matricula = $("#MATRICULA").val();
            var fabricante = $("#FABRICANTE").val();
            var modelo = $("#MODELO").val();
            var numero_serie = $("#NUMERO_SERIE").val();
            var fecha_fabricacion = $("#FECHA_FABRICACION").val();
            var peso_aeronave = $("#PESO_AERONAVE").val();
            var propietario_aeronave = $("#PROPIETARIO_AERONAVE").data("kendoComboBox").value();
            var explotador_arrendador = $("#EXPLOTADOR_ARRENDADOR").data("kendoComboBox").value();

            for (var i = 0; i < data.length; i++) {
                if (data[i].MATRICULA == matricula) {
                    bootbox.alert('<h4 class="text-center">Ya existe la matrícula en la tabla</h4>');
                    return;
                }
            }

            dataSource.insert(data.length, {
                XID_AERONAVE_SUCESO_AEREO: null,
                MATRICULA: matricula,
                FABRICANTE: fabricante,
                MODELO: modelo,
                NUMERO_SERIE: numero_serie,
                FECHA_FABRICACION: fecha_fabricacion,
                PESO_AERONAVE: peso_aeronave,
                PROPIETARIO_AERONAVE: propietario_aeronave,
                EXPLOTADOR_ARRENDADOR: explotador_arrendador
            });

            $("#btnEditMatricula").trigger("click");
        }
    });

    /**
     * DATOS DEL PILOTO AL MANDO Y TRIPULACIÓN
     */

    $("#NRO_LICENCIA").typeahead({
        items: "all",
        valueKey: "XID_LICENCIA",
        source: function (nro_licencia, asyncResults) {
            $.ajax({
                dataType: "json",
                url: "/SucesoCIAA/AjaxGetNroLicencia",
                data: {
                    NRO_LICENCIA: nro_licencia
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    return asyncResults(data.NroLicencias)
                }
            });
        },
        displayText: function (data) {
            return data.NRO_LICENCIA
        },
        updater: function (item) {
            $("#XID_LICENCIA").val(item.XID_LICENCIA);
            $("#btnSelNoLicencia").prop("disabled", false);
            return item;
        }
    });

    $("#gridNoLicencia").kendoGrid({
        columns: [
            { field: "XID_PILOTO_SUCESO_AEREO" },
            { field: "XID_LICENCIA" },
            { field: "XID_NACIONALIDAD" },
            { field: "NOMBRE_COMPLETO" },
            { field: "NRO_LICENCIA" },
            { field: "TIPO_LICENCIA" },
            { field: "HABILITACIONES" },
            { field: "NACIONALIDAD" },
            {
                template: '<button type="button" class="btn btn-danger" onclick="deleteNoLicencia(\'#: XID_LICENCIA #\')"><i class="fa fa-trash"></i></button>'
            }
        ],
    });

    $("#gridNoLicencia").data("kendoGrid").hideColumn("XID_PILOTO_SUCESO_AEREO");
    $("#gridNoLicencia").data("kendoGrid").hideColumn("XID_LICENCIA");
    $("#gridNoLicencia").data("kendoGrid").hideColumn("XID_NACIONALIDAD");

    $("#btnSelNoLicencia").click(function (e) {
        var grid = $("#gridNoLicencia").data("kendoGrid");
        if (grid) {
            var val = $("#NRO_LICENCIA").val();
            if (!val) return;

            var xid_licencia = $("#XID_LICENCIA").val();

            $.ajax({
                dataType: "json",
                url: "/SucesoCIAA/AjaxGetInfoLicencia",
                data: {
                    XID_LICENCIA: xid_licencia
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.Rpta) {
                        bootbox.alert('<h4 class="text-center">No se encuentra el número de licencia</h4>');
                        disableSelNoLicencia();
                        desbloqObject();
                        return;
                    }

                    var dataSource = grid.dataSource;
                    var _data = dataSource.data();

                    for (var i = 0; i < _data.length; i++) {
                        if (_data[i].XID_LICENCIA == data.PilotoSuceso.XID_LICENCIA) {
                            bootbox.alert('<h4 class="text-center">Ya existe el número licencia en la tabla</h4>');
                            disableSelNoLicencia();
                            desbloqObject();
                            return;
                        }
                    }

                    dataSource.insert(data.length, {
                        XID_PILOTO_SUCESO_AEREO: null,
                        XID_LICENCIA: data.PilotoSuceso.XID_LICENCIA,
                        XID_NACIONALIDAD: data.PilotoSuceso.XID_NACIONALIDAD,
                        NOMBRE_COMPLETO: data.PilotoSuceso.NOMBRE_COMPLETO,
                        NRO_LICENCIA: data.PilotoSuceso.NRO_LICENCIA,
                        TIPO_LICENCIA: data.PilotoSuceso.TIPO_LICENCIA,
                        HABILITACIONES: data.PilotoSuceso.HABILITACIONES,
                        NACIONALIDAD: data.PilotoSuceso.NACIONALIDAD
                    });

                    disableSelNoLicencia();
                    desbloqObject();
                }
            });
        }
    });

    /**
     * NACIONALIDAD DE LA TRIPULACIÓN
     */ 

    $("#gridCantTripulacion").kendoGrid({
        columns: [
            { field: "XID_TRIPU_SUCESO_AEREO" },
            { field: "XID_NACIONALIDAD" },
            { field: "CANTIDAD" },
            { field: "NACIONALIDAD" },
            {
                template: '<button type="button" class="btn btn-danger" onclick="deleteCantTripulacion(\'#: XID_NACIONALIDAD #\')"><i class="fa fa-trash"></i></button>'
            }
        ],
    });

    $("#gridCantTripulacion").data("kendoGrid").hideColumn("XID_TRIPU_SUCESO_AEREO");
    $("#gridCantTripulacion").data("kendoGrid").hideColumn("XID_NACIONALIDAD");

    $("#btnAddCantTripulacion").click(function (e) {
        var grid = $("#gridCantTripulacion").data("kendoGrid");
        if (grid) {
            if (!valErrCantTripulacion()) return;

            var dataSource = grid.dataSource;
            var data = dataSource.data();

            var xid_nacionalidad = $("#XID_NACIONALIDAD_TRIPULACION").val();
            var cantidad = $("#CANTIDAD_TRIPULACION").val();
            var nacionalidad = $("#XID_NACIONALIDAD_TRIPULACION").data("kendoComboBox").text();
            
            for (var i = 0; i < data.length; i++) {
                if (data[i].XID_NACIONALIDAD == xid_nacionalidad) {
                    bootbox.alert('<h4 class="text-center">Ya existe la nacionalidad en la tabla</h4>');
                    return;
                }
            }

            dataSource.insert(data.length, {
                XID_TRIPU_SUCESO_AEREO: null,
                XID_NACIONALIDAD: xid_nacionalidad,
                CANTIDAD: cantidad,
                NACIONALIDAD: nacionalidad
            });

            clearTxtTripulacion();
        }
    });

    /**
     * NACIONALIDAD DE LOS PASAJEROS
     */

    $("#gridCantPasajero").kendoGrid({
        columns: [
            { field: "XID_PASAJERO_SUCESO_AEREO" },
            { field: "XID_NACIONALIDAD" },
            { field: "CANTIDAD" },
            { field: "NACIONALIDAD" },
            {
                template: '<button type="button" class="btn btn-danger" onclick="deleteCantPasajero(\'#: XID_NACIONALIDAD #\')"><i class="fa fa-trash"></i></button>'
            }
        ],
    });

    $("#gridCantPasajero").data("kendoGrid").hideColumn("XID_PASAJERO_SUCESO_AEREO");
    $("#gridCantPasajero").data("kendoGrid").hideColumn("XID_NACIONALIDAD");

    $("#btnAddCantPasajero").click(function (e) {
        var grid = $("#gridCantPasajero").data("kendoGrid");
        if (grid) {
            if (!valErrCantPasajero()) return;

            var dataSource = grid.dataSource;
            var data = dataSource.data();

            var xid_nacionalidad = $("#XID_NACIONALIDAD_PASAJERO").val();
            var cantidad = $("#CANTIDAD_PASAJERO").val();
            var nacionalidad = $("#XID_NACIONALIDAD_PASAJERO").data("kendoComboBox").text();

            for (var i = 0; i < data.length; i++) {
                if (data[i].XID_NACIONALIDAD == xid_nacionalidad) {
                    bootbox.alert('<h4 class="text-center">Ya existe la nacionalidad en la tabla</h4>');
                    return;
                }
            }

            dataSource.insert(data.length, {
                XID_PASAJERO_SUCESO_AEREO: null,
                XID_NACIONALIDAD: xid_nacionalidad,
                CANTIDAD: cantidad,
                NACIONALIDAD: nacionalidad
            });

            clearTxtPasajero();
        }
    });

    /**
     * ADJUNTAR DOCUMENTO fileinput
     */

    $("#URL_ADJUNTAR_DOCUMENTO_1");

    $("#URL_ADJUNTAR_DOCUMENTO_2");

    /**
     * IDENTIFICACIÓN DE LA AUTORIDAD REMITENTE
     */

    $("#XID_INVESTIGADOR_ENCARGADO").css("width", "100%").kendoComboBox({
        dataTextField: "NOMBRE_COMPLETO",
        dataValueField: "XID_INVESTIGADOR_ENCARGADO",
        filter: "contains",
        select: function (e) {
            console.log(e.item.index())
            if (e.item.index() <= 0) {
                $("#divInvestigador").hide();
                return;
            }
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/SucesoCIAA/AjaxGetInfoInvestigadorCiaa",
                data: {
                    XID_INVESTIGADOR_CIAA: dataItem.XID_INVESTIGADOR_ENCARGADO
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.Rpta) {
                        bootbox.alert('<h4 class="text-center">No se encuentra el trabajador</h4>');
                        $("#divInvestigador").hide();
                        desbloqObject();
                        return;
                    }

                    $("#divInvestigador").show();
                    $("#XID_INVESTIGADOR_ENCARGADO").data("kendoComboBox").enable(false);

                    clearTxtInvestigador();

                    $("#FOTO_INVESTIGADOR").prop("src", "/Upload/foto_percard?img=" + data.Investigador.ARCHIVO_FOTO);
                    $("#FIRMA_INVESTIGADOR").prop("src", "/Upload/firma_percard?img=" + data.Investigador.ARCHIVO_FIRMA);
                    $("#NOMBRE_INVESTIGADOR").html(data.Investigador.NOMBRE_COMPLETO);
                    $("#CORREO_INVESTIGADOR").html(data.Investigador.CORREO);
                    $("#TELEFONO_INVESTIGADOR").html(data.Investigador.TELEFONO);

                    desbloqObject();
                }
            });
        }
    });

    $("#btnEditTrabajador").click(function (e) {
        $("#divInvestigador").hide();
        $("#XID_INVESTIGADOR_ENCARGADO").data("kendoComboBox").value("");
        $("#XID_INVESTIGADOR_ENCARGADO").data("kendoComboBox").enable();
    });

    $("input[name=FLG_MERCANCIAS_PELIGROSAS]").change(function (e) {
        if (this.value == "True") {
            $("#DETALLE_MERCANCIAS_PELIGROSAS").prop("disabled", false);
        } else {
            $("#DETALLE_MERCANCIAS_PELIGROSAS").val("");
            $("#DETALLE_MERCANCIAS_PELIGROSAS").parent().find(".char-num").text(200);
            $("#DETALLE_MERCANCIAS_PELIGROSAS").prop("disabled", true);
        }
    });

    /**
     * CONFORMIDAD DE RECEPCION DE LA PRESENTE NOTIFICACION
     */

    $("#TELEFONO_OPERADOR").css("width", "100%").kendoMaskedTextBox({
        mask: "000 000 000"
    });

    $("#gridOperador").kendoGrid({
        columns: [
            { field: "XID_RECEPCION_SUCESO_AEREO" },
            { field: "NOMBRE" },
            { field: "CARGO" },
            { field: "FECHA" },
            { field: "EMAIL" },
            { field: "TELEFONO" },
            {
                template: '<button type="button" class="btn btn-danger" onclick="deleteOperador(\'#: EMAIL #\')"><i class="fa fa-trash"></i></button>'
            }
        ],
    });

    $("#gridOperador").data("kendoGrid").hideColumn("XID_RECEPCION_SUCESO_AEREO");

    $("#btnAddOperador").click(function (e) {
        var grid = $("#gridOperador").data("kendoGrid");
        if (grid) {
            if (!valErrOperador()) return;

            var dataSource = grid.dataSource;
            var data = dataSource.data();

            var xid_cargo_operador = $("#XID_CARGO_OPERADOR").val();
            var nombre = $("#NOMBRE_OPERADOR").val();
            var cargo = $("#XID_CARGO_OPERADOR").data("kendoDropDownList").text();
            var email = $("#EMAIL_OPERADOR").val();
            var fecha = $("#FECHA_OPERADOR").val();
            var telefono = $("#TELEFONO_OPERADOR").val();
             
            for (var i = 0; i < data.length; i++) {
                if (data[i].EMAIL == email) {
                    bootbox.alert('<h4 class="text-center">Ya existe el email en la tabla</h4>');
                    return;
                }
            }

            dataSource.insert(data.length, {
                XID_RECEPCION_SUCESO_AEREO: null,
                XID_CARGO_OPERADOR: xid_cargo_operador,
                NOMBRE: nombre,
                EMAIL: email,
                TELEFONO: telefono,
                CARGO: cargo,
                FECHA: fecha
            });

            clearTxtOperador();
        }
    });

    /**
     * FORMULARIO de REGISTRO de SUCESO AEREO
     */

    $("#frmSucesoAereo").submit(function (e) {
        e.preventDefault();

        var flg_confidencias = $("input[name=FLG_CONFIDENCIAS]:checked").val();
        var xid_clasificacion_suceso = $("#XID_CLASIFICACION_SUCESO").val();
        var codigo_ciaa = $("#CODIGO_CIAA").val();
        var informacion_basica = $("#INFORMACION_BASICA").val();
        var xid_fase_vuelo_suceso = $("#XID_FASE_VUELO_SUCESO").val();
        var xids_categoria_suceso = $("#XIDS_CATEGORIA_SUCESO").val();
        var xid_tipo_operacion_suceso = $("#XID_TIPO_OPERACION_SUCESO").val();
        var tripulacion = $("#TRIPULACION").val();
        var pasajeros = $("#PASAJEROS").val();
        var otros = $("#OTROS").val();
        var arr_aeronave_suceso_aereo = $("#gridMatricula").data("kendoGrid").dataSource.data();
        var xid_departamento = $("#XID_DEPARTAMENTO").val();
        var xid_provincia = $("#XID_PROVINCIA").val();
        var xid_distrito = $("#XID_DISTRITO").val();
        var ubicacion = $("#UBICACION").val();
        var s_grados = $("#S_GRADOS").val();
        var s_minutos = $("#S_MINUTOS").val();
        var s_segundos = $("#S_SEGUNDOS").val();
        var o_grados = $("#O_GRADOS").val();
        var o_minutos = $("#O_MINUTOS").val();
        var o_segundos = $("#O_SEGUNDOS").val();
        var fecha_utc = $("#FECHA_UTC").val();
        var hora_utc = $("#HORA_UTC").val();
        var fecha_local = $("#FECHA_LOCAL").val();
        var hora_local = $("#HORA_LOCAL").val();
        var arr_piloto_suceso_aereo = $("#gridNoLicencia").data("kendoGrid").dataSource.data();
        var arr_tripu_suceso_aereo = $("#gridCantTripulacion").data("kendoGrid").dataSource.data();
        var arr_pasajero_suceso_aereo  = $("#gridCantPasajero").data("kendoGrid").dataSource.data();
        var ultimo_punto_salida = $("#ULTIMO_PUNTO_SALIDA").val();
        var punto_aterrizaje_previsto = $("#PUNTO_ATERRIZAJE_PREVISTO").val();
        var numero_tripulantes_muertos = $("#NUMERO_TRIPULANTES_MUERTOS").val();
        var numero_pasajeros_muertos = $("#NUMERO_PASAJEROS_MUERTOS").val();
        var numero_otros_muertos = $("#NUMERO_OTROS_MUERTOS").val();
        var numero_tripulantes_graves = $("#NUMERO_TRIPULANTES_GRAVES").val();
        var numero_pasajeros_graves = $("#NUMERO_PASAJEROS_GRAVES").val();
        var numero_otros_graves = $("#NUMERO_OTROS_GRAVES").val();
        var numero_tripulantes_leves = $("#NUMERO_TRIPULANTES_LEVES").val();
        var numero_pasajeros_leves = $("#NUMERO_PASAJEROS_LEVES").val();
        var numero_otros_leves = $("#NUMERO_OTROS_LEVES").val();
        var numero_tripulantes_ilesos = $("#NUMERO_TRIPULANTES_ILESOS").val();
        var numero_pasajeros_ilesos = $("#NUMERO_PASAJEROS_ILESOS").val();
        var numero_otros_ilesos = $("#NUMERO_OTROS_ILESOS").val();
        var alcance_investigacion = $("#ALCANCE_INVESTIGACION").val();
        var delegacion_estado_suceso = $("#DELEGACION_ESTADO_SUCESO").val();
        var caracteristicas_fisicas = $("#CARACTERISTICAS_FISICAS").val();
        var dificultades_acceso = $("#DIFICULTADES_ACCESO").val();
        var xid_autoridad_remitente = $("#XID_AUTORIDAD_REMITENTE").val();
        var xid_investigador_encargado = $("#XID_INVESTIGADOR_ENCARGADO").val();
        var fecha_autoridad_remitente = $("#FECHA_AUTORIDAD_REMITENTE").val();
        var flg_mercancias_peligrosas = $("input[name=FLG_MERCANCIAS_PELIGROSAS]:checked").val();;
        var detalle_mercancias_peligrosas = $("#DETALLE_MERCANCIAS_PELIGROSAS").val();
        var arr_recepcion_suceso_aereo = $("#gridOperador").data("kendoGrid").dataSource.data();
        
        var oGenmSucesoAereo = {
            FLG_CONFIDENCIAS: flg_confidencias,
            XID_CLASIFICACION_SUCESO: xid_clasificacion_suceso,
            CODIGO_CIAA: codigo_ciaa,
            INFORMACION_BASICA: informacion_basica,
            XID_FASE_VUELO_SUCESO: xid_fase_vuelo_suceso,
            XIDS_CATEGORIA_SUCESO: xids_categoria_suceso,
            XID_TIPO_OPERACION_SUCESO: xid_tipo_operacion_suceso,
            TRIPULACION: tripulacion,
            PASAJEROS: pasajeros,
            OTROS: otros,
            L_AERONAVE_SUCESO_AEREO: arr_aeronave_suceso_aereo,
            XID_DEPARTAMENTO: xid_departamento,
            XID_PROVINCIA: xid_provincia,
            XID_DISTRITO: xid_distrito,
            UBICACION: ubicacion,
            S_GRADOS: s_grados,
            S_MINUTOS: s_minutos,
            S_SEGUNDOS: s_segundos,
            O_GRADOS: o_grados,
            O_MINUTOS: o_minutos,
            O_SEGUNDOS: o_segundos,
            FECHA_UTC: fecha_utc,
            HORA_UTC: hora_utc,
            FECHA_LOCAL: fecha_local,
            HORA_LOCAL: hora_local,
            L_PILOTO_SUCESO_AEREO: arr_piloto_suceso_aereo,
            L_TRIPU_SUCESO_AEREO: arr_tripu_suceso_aereo,
            L_PASAJERO_SUCESO_AEREO: arr_pasajero_suceso_aereo,
            ULTIMO_PUNTO_SALIDA: ultimo_punto_salida,
            PUNTO_ATERRIZAJE_PREVISTO: punto_aterrizaje_previsto,
            NUMERO_TRIPULANTES_MUERTOS: numero_tripulantes_muertos,
            NUMERO_PASAJEROS_MUERTOS: numero_pasajeros_muertos,
            NUMERO_OTROS_MUERTOS: numero_otros_muertos,
            NUMERO_TRIPULANTES_GRAVES: numero_tripulantes_graves,
            NUMERO_PASAJEROS_GRAVES: numero_pasajeros_graves,
            NUMERO_OTROS_GRAVES: numero_otros_graves,
            NUMERO_TRIPULANTES_LEVES: numero_tripulantes_leves,
            NUMERO_PASAJEROS_LEVES: numero_pasajeros_leves,
            NUMERO_OTROS_LEVES: numero_otros_leves,
            NUMERO_TRIPULANTES_ILESOS: numero_tripulantes_ilesos,
            NUMERO_PASAJEROS_ILESOS: numero_pasajeros_ilesos,
            NUMERO_OTROS_ILESOS: numero_otros_ilesos,
            ALCANCE_INVESTIGACION: alcance_investigacion,
            DELEGACION_ESTADO_SUCESO: delegacion_estado_suceso,
            CARACTERISTICAS_FISICAS: caracteristicas_fisicas,
            DIFICULTADES_ACCESO: dificultades_acceso,
            XID_AUTORIDAD_REMITENTE: xid_autoridad_remitente,
            XID_INVESTIGADOR_ENCARGADO: xid_investigador_encargado,
            FECHA_AUTORIDAD_REMITENTE: fecha_autoridad_remitente,
            FLG_MERCANCIAS_PELIGROSAS: flg_mercancias_peligrosas,
            DETALLE_MERCANCIAS_PELIGROSAS: detalle_mercancias_peligrosas,
            L_RECEPCION_SUCESO_AEREO: arr_recepcion_suceso_aereo
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/SucesoCIAA/AjaxSaveSucesoAereo",
            contentType: "application/json",
            data: JSON.stringify(oGenmSucesoAereo),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.Rpta) {
                    desbloqObject();
                    divErrSucesoAereo(data.Errors);
                    return;
                }

                desbloqObject();

                bootbox.alert({
                    message: '<h4 class="text-center">' + data.Message + '</h4>',
                    callback: function () {
                        bloquoteObject();
                        $(location).prop("href", "/SucesoCIAA/Index");
                    }
                });
            }
        });
    });
});

function countChar(ctrl, max) {
    var len = ctrl.value.length;
    if (len >= max) {
        ctrl.value = ctrl.value.substring(0, max);
        $(ctrl).parent().find(".char-num").text(0)
    } else {
        $(ctrl).parent().find(".char-num").text(max - len);
    }
}

function clearTxtAeronave() {
    $("#MATRICULA").val("");
    $("#FABRICANTE").val("");
    $("#MODELO").val("");
    $("#NUMERO_SERIE").val("");
    $("#FECHA_FABRICACION").val("");
    $("#PESO_AERONAVE").val("");
    $("#PROPIETARIO_AERONAVE").data("kendoComboBox").value("");
    $("#EXPLOTADOR_ARRENDADOR").data("kendoComboBox").value("");
}

function enableTxtAeronave() {
    $("#MATRICULA").prop("disabled", false);
    $("#FABRICANTE").prop("disabled", false);
    $("#MODELO").prop("disabled", false);
    $("#NUMERO_SERIE").prop("disabled", false);
    $("#FECHA_FABRICACION").prop("disabled", false);
    $("#PESO_AERONAVE").prop("disabled", false);
    $("#PROPIETARIO_AERONAVE").data("kendoComboBox").enable();
    $("#EXPLOTADOR_ARRENDADOR").data("kendoComboBox").enable();
}

function disableTxtAeronave() {
    $("#MATRICULA").prop("disabled", true);
    $("#FABRICANTE").prop("disabled", true);
    $("#MODELO").prop("disabled", true);
    $("#NUMERO_SERIE").prop("disabled", true);
    $("#FECHA_FABRICACION").prop("disabled", true);
    $("#PESO_AERONAVE").prop("disabled", true);
    $("#PROPIETARIO_AERONAVE").data("kendoComboBox").enable(false);
    $("#EXPLOTADOR_ARRENDADOR").data("kendoComboBox").enable(false);
}

function enableEditAeronave() {
    $("#btnEditMatricula").show();
    $("#btnSelMatricula").hide();

    clearTxtAeronave();
}

function divErrMatricula(err, color) {
    if (err == "") {
        $("#divErrMatricula").html(err);
        $("#divErrMatricula").hide();
        return;
    }

    $("#divErrMatricula").removeClass("text-danger text-success");

    $("#divErrMatricula").html(err);
    $("#divErrMatricula").show();
    
    $("#divErrMatricula").addClass(color);
}

function deleteMatricula(matricula) {
    var grid = $("#gridMatricula").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        var data = dataSource.data();

        for (var i = 0; i < data.length; i++) {
            if (data[i].MATRICULA == matricula) dataSource.remove(data[i]);
        }
    }
}

function deleteNoLicencia(xid_licencia) {
    var grid = $("#gridNoLicencia").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        var data = dataSource.data();

        for (var i = 0; i < data.length; i++) {
            if (data[i].XID_LICENCIA == xid_licencia) dataSource.remove(data[i]);
        }
    }
}

function disableSelNoLicencia() {
    $("#btnSelNoLicencia").prop("disabled", true);
    $("#NRO_LICENCIA").val("");
    $("#XID_LICENCIA").val("");
}

function clearTxtTripulacion() {
    $("#CANTIDAD_TRIPULACION").val("");
    $("#XID_NACIONALIDAD_TRIPULACION").data("kendoComboBox").value("");
}

function deleteCantTripulacion(xid_nacionalidad) {
    var grid = $("#gridCantTripulacion").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        var data = dataSource.data();

        for (var i = 0; i < data.length; i++) {
            if (data[i].XID_NACIONALIDAD == xid_nacionalidad) dataSource.remove(data[i]);
        }
    }
}

function valErrCantTripulacion() {
    var err = [];
    var errors = "";

    var cantidad = $("#CANTIDAD_TRIPULACION").val();
    var xid_nacionalidad = $("#XID_NACIONALIDAD_TRIPULACION").val();

    if (!$.isNumeric(cantidad) || cantidad <= 0)
        err.push("Ingrese una cantidad válida.");
    if (!xid_nacionalidad)
        err.push("Elige una nacionalidad válida.");

    if (err.length == 0) {
        $("#divErrCantTripulacion").html("");
        $("#divErrCantTripulacion").hide();
        return true;
    }

    for (var i = 0; i < err.length; i++) errors += "<li>" + err[i] + "</li>";

    $("#divErrCantTripulacion").html('<ul class="div-error">' + errors + "</ul>");
    $("#divErrCantTripulacion").show();

    return false;
}

function clearTxtPasajero() {
    $("#CANTIDAD_PASAJERO").val("");
    $("#XID_NACIONALIDAD_PASAJERO").data("kendoComboBox").value("");
}

function deleteCantPasajero(xid_nacionalidad) {
    var grid = $("#gridCantPasajero").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        var data = dataSource.data();

        for (var i = 0; i < data.length; i++) {
            if (data[i].XID_NACIONALIDAD == xid_nacionalidad) dataSource.remove(data[i]);
        }
    }
}

function valErrCantPasajero() {
    var err = [];
    var errors = "";

    var cantidad = $("#CANTIDAD_PASAJERO").val();
    var xid_nacionalidad = $("#XID_NACIONALIDAD_PASAJERO").val();

    if (!$.isNumeric(cantidad) || cantidad <= 0)
        err.push("Ingrese una cantidad válida.");
    if (!xid_nacionalidad)
        err.push("Elige una nacionalidad válida.");

    if (err.length == 0) {
        $("#divErrCantPasajero").html("");
        $("#divErrCantPasajero").hide();
        return true;
    }

    for (var i = 0; i < err.length; i++) errors += "<li>" + err[i] + "</li>";

    $("#divErrCantPasajero").html('<ul class="div-error">' + errors + "</ul>");
    $("#divErrCantPasajero").show();

    return false;
}

function clearTxtInvestigador() {
    $("#FOTO_INVESTIGADOR").html("");
    $("#NOMBRE_INVESTIGADOR").html("");
    $("#CORREO_INVESTIGADOR").html("");
    $("#TELEFONO_INVESTIGADOR").html("");
}

function clearTxtOperador() {
    $("#NOMBRE_OPERADOR").val("");
    $("#XID_CARGO_OPERADOR").data("kendoDropDownList").value("");
    $("#EMAIL_OPERADOR").val("");
    $("#FECHA_OPERADOR").val("");
    $("#TELEFONO_OPERADOR").val("");
}

function deleteOperador(email) {
    var grid = $("#gridOperador").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        var data = dataSource.data();

        for (var i = 0; i < data.length; i++) {
            if (data[i].EMAIL == email) dataSource.remove(data[i]);
        }
    }
}

function valErrOperador() {
    var err = [];
    var errors = "";
    var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;

    var nombre = $("#NOMBRE_OPERADOR").val();
    var xid_cargo_operador = $("#XID_CARGO_OPERADOR").val();
    var email = $("#EMAIL_OPERADOR").val();
    var fecha = $("#FECHA_OPERADOR").val();
    var telefono = $("#TELEFONO_OPERADOR").val();

    if (!nombre)
        err.push("Ingrese un nombre válido.");
    if (!xid_cargo_operador)
        err.push("Elige un cargo válido.");
    if (!email || !regex.test(email))
        err.push("Ingrese un email válido.");
    if (!fecha)
        err.push("Ingrese una fecha válida.");
    if (!telefono)
        err.push("Ingrese un teléfono válido.");

    if (err.length == 0) {
        $("#divErrOperador").html("");
        $("#divErrOperador").hide();
        return true;
    }

    for (var i = 0; i < err.length; i++) errors += "<li>" + err[i] + "</li>";

    $("#divErrOperador").html('<ul class="div-error">' + errors + "</ul>");
    $("#divErrOperador").show();

    return false;
}

function divErrSucesoAereo(err) {
    var errors = "";

    $("#frmSucesoAereo").find(".form-group").removeClass("has-error");
    $("#frmSucesoAereo").find(".form-group").find(".help-block").remove();
    $("#frmSucesoAereo").find(".mobile").find(".help-block").remove();

    $("#divErrSucesoAereo").hide();
    $("#ulErrorSucesoAereo").empty("");

    $.each(err, function (key, value) {
        for (var i = 0; i < value.length; i++) {
            if (key == "*") {
                $("#ulErrorSucesoAereo").append("<li>" + value + "</li>");
            } else {
                $("#" + key).parents(".form-group").addClass("has-error");
                if ($("#" + key).closest(".col-md-7").length > 0) {
                    $("#" + key).after('<span class="help-block">' + value[i].ErrorMessage + '</span>');
                }
                else {
                    $("#" + key).parents(".form-group").append('<span class="help-block">' + value[i].ErrorMessage + '</span>');
                    $(".mobile." + key).append('<span class="help-block text-danger">' + value[i].ErrorMessage + '</span>');
                }
            }
        }
        $("#divErrSucesoAereo").show();
    });
}