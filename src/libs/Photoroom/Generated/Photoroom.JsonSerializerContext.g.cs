
#nullable enable

namespace Photoroom
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::Photoroom.JsonConverters.RemoveBackgroundPostParamsFormatJsonConverter),

            typeof(global::Photoroom.JsonConverters.RemoveBackgroundPostParamsFormatNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.RemoveBackgroundPostParamsChannelsJsonConverter),

            typeof(global::Photoroom.JsonConverters.RemoveBackgroundPostParamsChannelsNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.RemoveBackgroundPostParamsSizeJsonConverter),

            typeof(global::Photoroom.JsonConverters.RemoveBackgroundPostParamsSizeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.RemoveBackgroundPostParamsCropJsonConverter),

            typeof(global::Photoroom.JsonConverters.RemoveBackgroundPostParamsCropNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.RemoveBackgroundPostParamsDespillJsonConverter),

            typeof(global::Photoroom.JsonConverters.RemoveBackgroundPostParamsDespillNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.VisualQaV3RequestFeaturesVariant2ItemJsonConverter),

            typeof(global::Photoroom.JsonConverters.VisualQaV3RequestFeaturesVariant2ItemNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.VisualQaRequestFeatureJsonConverter),

            typeof(global::Photoroom.JsonConverters.VisualQaRequestFeatureNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetBackgroundBlurModeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetBackgroundBlurModeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetBackgroundExpandPromptModeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetBackgroundExpandPromptModeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetBackgroundScalingJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetBackgroundScalingNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetBeautifyModeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetBeautifyModeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetBeautifyOnSubjectMismatchJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetBeautifyOnSubjectMismatchNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetColorSpaceJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetColorSpaceNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetContentCredentialsModeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetContentCredentialsModeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetExportFormatJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetExportFormatNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetFlatLaySizeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetFlatLaySizeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetGhostMannequinSizeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetGhostMannequinSizeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetHorizontalAlignmentJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetHorizontalAlignmentNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetImageFromPromptSizeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetImageFromPromptSizeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetKeepExistingAlphaChannelJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetKeepExistingAlphaChannelNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageHorizontalAlignmentJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageHorizontalAlignmentNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageImageFromPromptSizeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageImageFromPromptSizeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageRemoveBackgroundJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageRemoveBackgroundNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageSegmentationModeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageSegmentationModeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageUseForAIBackgroundJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageUseForAIBackgroundNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageVerticalAlignmentJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLayersVariant2ImageVerticalAlignmentNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLightingModeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetLightingModeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetPreserveMetadataJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetPreserveMetadataNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetReferenceBoxJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetReferenceBoxNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetScalingJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetScalingNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetSegmentationModeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetSegmentationModeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetShadowDirectionOverride2JsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetShadowDirectionOverride2NullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetShadowModeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetShadowModeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetShadowSpreadOverride2JsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetShadowSpreadOverride2NullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetShadowSubjectPoseOverride2JsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetShadowSubjectPoseOverride2NullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetTextRemovalModeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetTextRemovalModeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetUpscaleDownscaleIfNeededJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetUpscaleDownscaleIfNeededNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetUpscaleModeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetUpscaleModeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVerticalAlignmentJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVerticalAlignmentNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVirtualModelModelVariant1PresetNameJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVirtualModelModelVariant1PresetNameNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVirtualModelPoseJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVirtualModelPoseNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVirtualModelQualityJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVirtualModelQualityNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVirtualModelSceneVariant1PresetNameJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVirtualModelSceneVariant1PresetNameNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVirtualModelSizeJsonConverter),

            typeof(global::Photoroom.JsonConverters.EditImageGetVirtualModelSizeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.VisualQaV3ResponseClothingItemDetectionItemCategoryJsonConverter),

            typeof(global::Photoroom.JsonConverters.VisualQaV3ResponseClothingItemDetectionItemCategoryNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.VisualQaV3ResponseMainGarmentTypeJsonConverter),

            typeof(global::Photoroom.JsonConverters.VisualQaV3ResponseMainGarmentTypeNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.VisualQaResponseClothingItemDetectionItemCategoryJsonConverter),

            typeof(global::Photoroom.JsonConverters.VisualQaResponseClothingItemDetectionItemCategoryNullableJsonConverter),

            typeof(global::Photoroom.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<global::Photoroom.VisualQaV3RequestFeaturesVariant2Item>>),

            typeof(global::Photoroom.JsonConverters.AnyOfJsonConverter<string, string, global::Photoroom.EditImageGetBackgroundExpandPrompt2>),

            typeof(global::Photoroom.JsonConverters.AnyOfJsonConverter<global::Photoroom.EditImageGetLayersVariant1, global::Photoroom.EditImageGetLayersVariant2>),

            typeof(global::Photoroom.JsonConverters.AnyOfJsonConverter<double?, global::Photoroom.EditImageGetShadowDirectionOverride2?>),

            typeof(global::Photoroom.JsonConverters.AnyOfJsonConverter<double?, global::Photoroom.EditImageGetShadowSpreadOverride2?>),

            typeof(global::Photoroom.JsonConverters.AnyOfJsonConverter<double?, global::Photoroom.EditImageGetShadowSubjectPoseOverride2?>),

            typeof(global::Photoroom.JsonConverters.AnyOfJsonConverter<global::Photoroom.EditImageGetVirtualModelModelVariant1, global::Photoroom.EditImageGetVirtualModelModelVariant2>),

            typeof(global::Photoroom.JsonConverters.AnyOfJsonConverter<global::Photoroom.EditImageGetVirtualModelSceneVariant1, global::Photoroom.EditImageGetVirtualModelSceneVariant2>),

            typeof(global::Photoroom.JsonConverters.AnyOfJsonConverter<global::Photoroom.AccountDetailsV2ResponseVariant1, global::Photoroom.AccountDetailsV2ResponseUsageBasedEnterprisePlan>),

            typeof(global::Photoroom.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.PaymentError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.PaymentErrorError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.UnknownError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.UnknownErrorError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageBadRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageBadRequestError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.RemoveBackgroundPostParams))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.RemoveBackgroundPostParamsFormat), TypeInfoPropertyName = "RemoveBackgroundPostParamsFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.RemoveBackgroundPostParamsChannels), TypeInfoPropertyName = "RemoveBackgroundPostParamsChannels2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.RemoveBackgroundPostParamsSize), TypeInfoPropertyName = "RemoveBackgroundPostParamsSize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.RemoveBackgroundPostParamsCrop), TypeInfoPropertyName = "RemoveBackgroundPostParamsCrop2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.RemoveBackgroundPostParamsDespill), TypeInfoPropertyName = "RemoveBackgroundPostParamsDespill2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.RenderImagePostParams))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImagePostRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<byte[]>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3Request))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AnyOf<string, global::System.Collections.Generic.IList<global::Photoroom.VisualQaV3RequestFeaturesVariant2Item>>), TypeInfoPropertyName = "AnyOfStringIListVisualQaV3RequestFeaturesVariant2Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Photoroom.VisualQaV3RequestFeaturesVariant2Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3RequestFeaturesVariant2Item), TypeInfoPropertyName = "VisualQaV3RequestFeaturesVariant2Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Photoroom.VisualQaRequestFeature>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaRequestFeature), TypeInfoPropertyName = "VisualQaRequestFeature2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetBackgroundBlurMode), TypeInfoPropertyName = "EditImageGetBackgroundBlurMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AnyOf<string, string, global::Photoroom.EditImageGetBackgroundExpandPrompt2>), TypeInfoPropertyName = "AnyOfStringStringEditImageGetBackgroundExpandPrompt22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetBackgroundExpandPrompt2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetBackgroundExpandPromptMode), TypeInfoPropertyName = "EditImageGetBackgroundExpandPromptMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetBackgroundScaling), TypeInfoPropertyName = "EditImageGetBackgroundScaling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetBeautifyMode), TypeInfoPropertyName = "EditImageGetBeautifyMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetBeautifyOnSubjectMismatch), TypeInfoPropertyName = "EditImageGetBeautifyOnSubjectMismatch2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetColorSpace), TypeInfoPropertyName = "EditImageGetColorSpace2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetContentCredentialsMode), TypeInfoPropertyName = "EditImageGetContentCredentialsMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetExportFormat), TypeInfoPropertyName = "EditImageGetExportFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetFlatLaySize), TypeInfoPropertyName = "EditImageGetFlatLaySize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetGhostMannequinSize), TypeInfoPropertyName = "EditImageGetGhostMannequinSize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetHorizontalAlignment), TypeInfoPropertyName = "EditImageGetHorizontalAlignment2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetImageFromPromptSize), TypeInfoPropertyName = "EditImageGetImageFromPromptSize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetKeepExistingAlphaChannel), TypeInfoPropertyName = "EditImageGetKeepExistingAlphaChannel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AnyOf<global::Photoroom.EditImageGetLayersVariant1, global::Photoroom.EditImageGetLayersVariant2>), TypeInfoPropertyName = "AnyOfEditImageGetLayersVariant1EditImageGetLayersVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant1Text))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant2Image))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant2ImageHorizontalAlignment), TypeInfoPropertyName = "EditImageGetLayersVariant2ImageHorizontalAlignment2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant2ImageImageFromPrompt))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant2ImageImageFromPromptSize), TypeInfoPropertyName = "EditImageGetLayersVariant2ImageImageFromPromptSize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant2ImageRemoveBackground), TypeInfoPropertyName = "EditImageGetLayersVariant2ImageRemoveBackground2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant2ImageSegmentation))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant2ImageSegmentationMode), TypeInfoPropertyName = "EditImageGetLayersVariant2ImageSegmentationMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant2ImageUseForAIBackground), TypeInfoPropertyName = "EditImageGetLayersVariant2ImageUseForAIBackground2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLayersVariant2ImageVerticalAlignment), TypeInfoPropertyName = "EditImageGetLayersVariant2ImageVerticalAlignment2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetLightingMode), TypeInfoPropertyName = "EditImageGetLightingMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetPreserveMetadata), TypeInfoPropertyName = "EditImageGetPreserveMetadata2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetReferenceBox), TypeInfoPropertyName = "EditImageGetReferenceBox2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetScaling), TypeInfoPropertyName = "EditImageGetScaling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetSegmentationMode), TypeInfoPropertyName = "EditImageGetSegmentationMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AnyOf<double?, global::Photoroom.EditImageGetShadowDirectionOverride2?>), TypeInfoPropertyName = "AnyOfDoubleEditImageGetShadowDirectionOverride22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetShadowDirectionOverride2), TypeInfoPropertyName = "EditImageGetShadowDirectionOverride22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetShadowMode), TypeInfoPropertyName = "EditImageGetShadowMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AnyOf<double?, global::Photoroom.EditImageGetShadowSpreadOverride2?>), TypeInfoPropertyName = "AnyOfDoubleEditImageGetShadowSpreadOverride22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetShadowSpreadOverride2), TypeInfoPropertyName = "EditImageGetShadowSpreadOverride22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AnyOf<double?, global::Photoroom.EditImageGetShadowSubjectPoseOverride2?>), TypeInfoPropertyName = "AnyOfDoubleEditImageGetShadowSubjectPoseOverride22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetShadowSubjectPoseOverride2), TypeInfoPropertyName = "EditImageGetShadowSubjectPoseOverride22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetTextRemovalMode), TypeInfoPropertyName = "EditImageGetTextRemovalMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetUpscaleDownscaleIfNeeded), TypeInfoPropertyName = "EditImageGetUpscaleDownscaleIfNeeded2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetUpscaleMode), TypeInfoPropertyName = "EditImageGetUpscaleMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVerticalAlignment), TypeInfoPropertyName = "EditImageGetVerticalAlignment2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AnyOf<global::Photoroom.EditImageGetVirtualModelModelVariant1, global::Photoroom.EditImageGetVirtualModelModelVariant2>), TypeInfoPropertyName = "AnyOfEditImageGetVirtualModelModelVariant1EditImageGetVirtualModelModelVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelModelVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelModelVariant1Preset))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelModelVariant1PresetName), TypeInfoPropertyName = "EditImageGetVirtualModelModelVariant1PresetName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelModelVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelModelVariant2Custom))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelPose), TypeInfoPropertyName = "EditImageGetVirtualModelPose2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelQuality), TypeInfoPropertyName = "EditImageGetVirtualModelQuality2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AnyOf<global::Photoroom.EditImageGetVirtualModelSceneVariant1, global::Photoroom.EditImageGetVirtualModelSceneVariant2>), TypeInfoPropertyName = "AnyOfEditImageGetVirtualModelSceneVariant1EditImageGetVirtualModelSceneVariant22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelSceneVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelSceneVariant1Preset))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelSceneVariant1PresetName), TypeInfoPropertyName = "EditImageGetVirtualModelSceneVariant1PresetName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelSceneVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelSceneVariant2Custom))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetVirtualModelSize), TypeInfoPropertyName = "EditImageGetVirtualModelSize2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.RemoveBackgroundResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.RemoveBackgroundResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.RemoveBackgroundResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AccountDetailsV1Response))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AccountDetailsV1ResponseCredits))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AccountDetailsV1Response2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AccountDetailsV1ResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AnyOf<global::Photoroom.AccountDetailsV2ResponseVariant1, global::Photoroom.AccountDetailsV2ResponseUsageBasedEnterprisePlan>), TypeInfoPropertyName = "AnyOfAccountDetailsV2ResponseVariant1AccountDetailsV2ResponseUsageBasedEnterprisePlan2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AccountDetailsV2ResponseVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AccountDetailsV2ResponseVariant1Images))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AccountDetailsV2ResponseUsageBasedEnterprisePlan))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AccountDetailsV2ResponseUsageBasedEnterprisePlanBalance))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AccountDetailsV2Response2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AccountDetailsV2ResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3Response))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseClothingItemDetection))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Photoroom.VisualQaV3ResponseClothingItemDetectionItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseClothingItemDetectionItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseClothingItemDetectionItemCategory), TypeInfoPropertyName = "VisualQaV3ResponseClothingItemDetectionItemCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseMainGarment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseMainGarmentType), TypeInfoPropertyName = "VisualQaV3ResponseMainGarmentType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseMainGarmentColor))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseMainGarmentCategory))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Photoroom.VisualQaV3ResponseMainGarmentCategoryPathItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseMainGarmentCategoryPathItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseAiGenerated))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseHate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseViolence))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseText))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseOverallImageQuality))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseHumanElements))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseIsEcommerceProduct))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseIsFoodOrBeverage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseCropped))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseCroppedSubjectBoundingBox))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseShadowCastOverProduct))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseFashionFidelity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseFoodFidelity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3Response2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3ResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3Response3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3Response4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaV3Response5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseClothingItemDetection))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Photoroom.VisualQaResponseClothingItemDetectionItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseClothingItemDetectionItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseClothingItemDetectionItemCategory), TypeInfoPropertyName = "VisualQaResponseClothingItemDetectionItemCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeatures))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesAiGenerated))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesHate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesViolence))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesText))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesOverallImageQuality))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesHumanElements))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesIsEcommerceProduct))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesIsFoodOrBeverage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesCropped))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesCroppedSubjectBoundingBox))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesShadowCastOverProduct))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesFashionFidelity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseFeaturesFoodFidelity))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.VisualQaResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImageGetResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImagePostResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.EditImagePostResponseError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<byte[]>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Photoroom.AnyOf<string, global::System.Collections.Generic.List<global::Photoroom.VisualQaV3RequestFeaturesVariant2Item>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Photoroom.VisualQaV3RequestFeaturesVariant2Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Photoroom.VisualQaRequestFeature>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Photoroom.VisualQaV3ResponseClothingItemDetectionItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Photoroom.VisualQaV3ResponseMainGarmentCategoryPathItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Photoroom.VisualQaResponseClothingItemDetectionItem>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}