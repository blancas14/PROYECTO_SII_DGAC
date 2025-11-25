
$(function (e) {

    if (getUrlParameter('success') == '1') {
        addKendoMessage("success", "successTemplate", "SII-DGAC", "Se procesaron sus cambios exitosamente");
    }
    

        $('#FLG_IMG_RENIEC').bootstrapToggle({
            on: 'RENIEC',
            off: 'INSTTUCIONAL'
        });

        $("#FECHA_NACIMIENTO").kendoDatePicker();
        $("#FECHA_NACIMIENTO").kendoMaskedTextBox({
            mask: "00/00/0000"
        });

        if ($.trim($("#XID_TRABAJADOR").val()).length == 0)
            $(".ItemInfo").addClass("disabled");

        $("#tabs a").on("click", function (e) {
            e.preventDefault();
            if ($.trim($("#XID_TRABAJADOR").val()).length==0 && $(this).parent('li').hasClass('disabled'))
                return false;

            var url = $(this).attr('data-url');
            $(location).attr("href", url);

        });

        //EvaluaDocumentoPersonal();

        if($.trim($("#CORREO_INSTITUCIONAL").val()).length>0)
        {
            if ($("#FLG_IMG_RENIEC").prop("checked") != true) {
                _GetInfoColaborador($("#CORREO_INSTITUCIONAL").val());
            }            
        }

        $("#btnVerImagenInstitucional").click(function () {
            $("#FLG_IMG_RENIEC").bootstrapToggle('off');
            _GetInfoColaborador($("#CORREO_INSTITUCIONAL").val());
        });
        
        $("#FLG_IMG_RENIEC").change(function () {
            if ($(this).prop("checked") == true) {
                
                //$("#imgAccount").attr("src", 'https://via.placeholder.com/150');

                ConsultaInformacioReniec();

            } else {
                $("#divDatos_DNI_Adicional").hide();
                if ($.trim($("#CORREO_INSTITUCIONAL").val()).length > 0) {
                    _GetInfoColaborador($("#CORREO_INSTITUCIONAL").val());
                }
                else {
                    $("#imgAccount").attr("src", 'https://via.placeholder.com/150');
                    $("#CORREO_INSTITUCIONAL").addClass("valError");
                }
            }

        });
        
        $("#CORREO_INSTITUCIONAL").keyup(function () {
            //$("#imgAccount").attr("src", 'https://via.placeholder.com/150');
            $("#CORREO_INSTITUCIONAL").removeClass("valError");
            $("#CORREO_INSTITUCIONAL").removeClass("valSuccess");
        });


        $(".C_DEPARTAMENTO").change(function () {
            var _element = $(this).attr('id');
            var _specific = $(this).attr('specific');
            ChangeDepartamento(_element, _specific);
        });
        $(".C_PROVINCIA").change(function () {
            var _element = $(this).attr('id');
            var _specific = $(this).attr('specific');
            ChangeProvincia(_element, _specific);
        });

        $("#XID_TIPO_DOCUMENTO").change(function () {
            $("#NUMERO_DOCUMENTO").val('');
            EvaluaDocumentoPersonal();
            EvaluTipoDocumento($(this).val());
            $("#NUMERO_DOCUMENTO").focus();
        });

        function EvaluaDocumentoPersonal() {
            var texto = $("#XID_TIPO_DOCUMENTO option:selected").text();
            if (texto != 'DNI') {
                $("#btnConsultaDNI").attr("disabled", true);
                $("#btnConsultaDNI").hide();
                $("#FLG_IMG_RENIEC").bootstrapToggle('off')
                $("#FLG_IMG_RENIEC").attr("disabled","disabled");
            }
            else {
                $("#btnConsultaDNI").attr("disabled", false);
                $("#btnConsultaDNI").show();
                $("#FLG_IMG_RENIEC").bootstrapToggle('on')
                $("#FLG_IMG_RENIEC").removeAttr("disabled");
            }
        }

        function EvaluTipoDocumento(tipo_documento) {
            $.ajax({
                dataType: "json",
                url: "/Escalafon/EvaluaTipoDoc",
                data: {
                    XID_TIPO_DOCUMENTO: tipo_documento
                },
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    /*PROPIEADES DEL INPUT*/
                    $("#NUMERO_DOCUMENTO").attr('maxlength', data.max_caracter);
                    $("#NUMERO_DOCUMENTO").attr('minlength', data.min_caracter);
                    $("#NUMERO_DOCUMENTO").attr('data-valid', data.data_valid);
                    desbloqObject();
                }
            });
        }

        function ValidaSearchDocumento() {
            $(".valError").removeClass("valError");
            var objData = [];
            var flg = true;

            if ($("#XID_TIPO_DOCUMENTO").val() == null || $("#XID_TIPO_DOCUMENTO").val() == "") {
                flg = false;
                $("#XID_TIPO_DOCUMENTO").addClass("valError");
            }
            if ($("#NUMERO_DOCUMENTO").val().trim() == "" || $.trim($("#NUMERO_DOCUMENTO").val()).length!=8) {
                flg = false;
                $("#NUMERO_DOCUMENTO").addClass("valError");
            }

            if (!flg)
                bootbox.alert('SII-DGAC<br> Debe ingresar los datos solicitados');
            return flg;
        }

        $("#btnConsultaDNI").click(function ()
        {
            bootbox.confirm("¿Esta seguro de continuar con la consulta?", function (result) {
                if (result) {
                    ConsultaInformacioReniec();
                }
            });

            
        });

        function ConsultaInformacioReniec() {

            $("#divDatos_DNI_Adicional").hide();
            if (ValidaSearchDocumento()) {

                var DNI = $.trim($("#NUMERO_DOCUMENTO").val());
                if (DNI == "") {
                    bootbox.alert('SII-DGAC<br> Numero de documento no valido');
                    $("#NUMERO_DOCUMENTO").focus();
                } else {
                    $.ajax({
                        dataType: "json",
                        url: "/Escalafon/ServiciosDoc",
                        data: {
                            XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOCUMENTO").val(),
                            NUMERO_DOCUMENTO: DNI,
                            XPERSONANATURAL: $("#XPERSONANATURAL").val()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                            $("#btnConsultaDNI").attr("disabled", false);
                        },
                        success: function (data) {
                            
                            if (!data.rpta) {
                                if (!data.flg_consulta) {
                                    bootbox.alert('SII-DGAC<br>' + data.errores);
                                }
                                else {
                                    bootbox.alert('SII-DGAC<br>Ocurrio un error al procesar su solicitud');
                                    if ($("#FLG_IMG_RENIEC").prop("checked") == true)
                                        $("#imgAccount").attr("src", 'https://via.placeholder.com/150');
                                    $("#APELLIDO_PATERNO").val('');
                                    $("#APELLIDO_MATERNO").val('');
                                    $("#NOMBRE").val('');
                                    $("#DIRECCION_RENIEC").val('');
                                    $("#lblUbigeo").html('');
                                    $("#lblRestriccion").html('');
                                    $("#lblECivil").html('');
                                }

                            } else {
                                var PERSONA_NATURAL = data.data;
                                if ($("#FLG_IMG_RENIEC").prop("checked") == true)
                                    $("#imgAccount").attr("src", PERSONA_NATURAL.FOTO);
                                $("#APELLIDO_PATERNO").val(PERSONA_NATURAL.APELLIDO_PATERNO);
                                $("#APELLIDO_MATERNO").val(PERSONA_NATURAL.APELLIDO_MATERNO);
                                $("#NOMBRE").val(PERSONA_NATURAL.NOMBRE);
                                $("#DIRECCION_RENIEC").val(PERSONA_NATURAL.DIRECCION_RENIEC);
                                $("#lblUbigeo").html(PERSONA_NATURAL.UBIGEO);
                                $("#lblRestriccion").html(PERSONA_NATURAL.RESTRICCION);
                                $("#lblECivil").html(PERSONA_NATURAL.XTIPOESTADOCIVIL);
                                $("#divDatos_DNI_Adicional").show();
                            }

                            $("#btnConsultaDNI").attr("disabled", false);
                            desbloqObject();
                        }
                    });
                }

            }
        }


        function ChangeDepartamento(element, specific) {
            //alert($("#cbxDepartamento").val());
            CargarProvincia($('#' + element).val(), specific);
        }

        //Change Provincia
        function ChangeProvincia(element, specific) {
            CargarDistrito($('#' + element).val(), specific);
        }

        //Cargar Datos de Provincia
        function CargarProvincia(depart, specific) {
            var departamento = depart;
            console.log(departamento);
            var data;
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/PersonaNatural/CargarProvincia',
                type: 'POST',
                data: JSON.stringify({ XDEPARTAMENTO: departamento }),
                beforeSend: function () {

                },
                success: function (JsonResponse) {

                    data = JsonResponse.l_GENM_PROVINCIA;
                    console.log(data);
                    $('#' + 'XPROVINCIA_' + specific).find('option').remove();
                    $('#' + 'XPROVINCIA_' + specific).append($('<option>', {
                        value: '',
                        text: '[SELECCIONE]'
                    }));

                    $('#' + 'XDISTRITO_' + specific).find('option').remove();
                    $('#' + 'XDISTRITO_' + specific).append($('<option>', {
                        value: '',
                        text: '[SELECCIONE]'
                    }));

                    $.each(data, function (index, value) {
                        $('#' + 'XPROVINCIA_' + specific).append($('<option>', {
                            value: value.XPROVINCIA,
                            text: value.DESCRIPCION
                        }));
                    });

                    $('#' + 'XPROVINCIA_' + specific).removeAttr("disabled");

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
            });
        }

        //Cargar Datos de Distrito
        function CargarDistrito(provin, specific) {
            var provincia = provin;
            var data;
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/PersonaNatural/CargarDistrito',
                type: 'POST',
                data: JSON.stringify({ XPROVINCIA: provincia }),
                beforeSend: function () {
                },
                success: function (JsonResponse) {
                    data = JsonResponse.l_GENM_DISTRITO;

                    $('#' + 'XDISTRITO_' + specific).find('option').remove();
                    $('#' + 'XDISTRITO_' + specific).append($('<option>', {
                        value: '',
                        text: '[SELECCIONE]'
                    }));
                    $.each(data, function (index, value) {
                        $('#' + 'XDISTRITO_' + specific).append($('<option>', {
                            value: value.XDISTRITO,
                            text: value.DESCRIPCION
                        }));
                    });
                    $('#' + 'XDISTRITO_' + specific).removeAttr("disabled");
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
            });
        }

        function _GetInfoColaborador(xid_usuario) {
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/PersonaNatural/GetColaboradorIntitucional',
                type: 'POST',
                data: JSON.stringify({ LOGIN: xid_usuario }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (data.result.flag)
                    {
                        $("#imgAccount").removeAttr("src");
                        $("#imgAccount").attr("src", "data:image/png;base64," + data.o_GENM_TRABAJADOR.ARCHIVO_FOTO);
                        $("#CORREO_INSTITUCIONAL").addClass("valSuccess");
                    }
                    else {
                        $("#imgAccount").removeAttr("src");
                        $("#imgAccount").attr("src", 'https://via.placeholder.com/150');
                        $("#CORREO_INSTITUCIONAL").addClass("valError");
                    }

                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });
        }


        $("#NUEVO_PERSONAL").submit(function (e) {

            var formData = new FormData(document.getElementById("NUEVO_PERSONAL"));

            e.preventDefault();

            $.ajax({
                type: 'POST',
                url: "/Escalafon/SavePersonal",
                data: formData,
                dataType: "json",
                contentType: false,
                processData: false,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                        bootbox.alert("<div class='row'><div class='col-md-12'><strong>SII-DGAC</strong><hr>" + $("#div_error").html() + "</div></div>");
                    } else {
                        $(location).attr("href", data.url);
                    }
                    desbloqObject();
                }
            });
        });


        function getUrlParameter(name) {
            var url = window.location.href;
            name = name.replace(/[\[\]]/g, "\\$&");
            var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
                results = regex.exec(url);
            if (!results) return null;
            if (!results[2]) return '';
            return decodeURIComponent(results[2].replace(/\+/g, " "));
        }

    });
