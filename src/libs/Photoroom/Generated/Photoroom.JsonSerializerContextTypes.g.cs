
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Photoroom
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public byte[]? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.PaymentError? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.PaymentErrorError? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.UnknownError? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.UnknownErrorError? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageBadRequest? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageBadRequestError? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.RemoveBackgroundPostParams? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.RemoveBackgroundPostParamsFormat? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.RemoveBackgroundPostParamsChannels? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.RemoveBackgroundPostParamsSize? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.RemoveBackgroundPostParamsCrop? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.RemoveBackgroundPostParamsDespill? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.RenderImagePostParams? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImagePostRequest? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Guid? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<byte[]>? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3Request? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AnyOf<string, global::System.Collections.Generic.IList<global::Photoroom.VisualQaV3RequestFeaturesVariant2Item>>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Photoroom.VisualQaV3RequestFeaturesVariant2Item>? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3RequestFeaturesVariant2Item? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaRequest? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Photoroom.VisualQaRequestFeature>? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaRequestFeature? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetBackgroundBlurMode? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AnyOf<string, string, global::Photoroom.EditImageGetBackgroundExpandPrompt2>? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetBackgroundExpandPrompt2? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetBackgroundExpandPromptMode? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetBackgroundScaling? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetBeautifyMode? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetBeautifyOnSubjectMismatch? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetColorSpace? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetContentCredentialsMode? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetExportFormat? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetFlatLaySize? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetGhostMannequinSize? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetHorizontalAlignment? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetImageFromPromptSize? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetKeepExistingAlphaChannel? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AnyOf<global::Photoroom.EditImageGetLayersVariant1, global::Photoroom.EditImageGetLayersVariant2>? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant1? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant1Text? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant2? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant2Image? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant2ImageHorizontalAlignment? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant2ImageImageFromPrompt? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant2ImageImageFromPromptSize? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant2ImageRemoveBackground? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant2ImageSegmentation? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant2ImageSegmentationMode? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant2ImageUseForAIBackground? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLayersVariant2ImageVerticalAlignment? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetLightingMode? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetPreserveMetadata? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetReferenceBox? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetScaling? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetSegmentationMode? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AnyOf<double?, global::Photoroom.EditImageGetShadowDirectionOverride2?>? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetShadowDirectionOverride2? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetShadowMode? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AnyOf<double?, global::Photoroom.EditImageGetShadowSpreadOverride2?>? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetShadowSpreadOverride2? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AnyOf<double?, global::Photoroom.EditImageGetShadowSubjectPoseOverride2?>? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetShadowSubjectPoseOverride2? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetTextRemovalMode? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetUpscaleDownscaleIfNeeded? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetUpscaleMode? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVerticalAlignment? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AnyOf<global::Photoroom.EditImageGetVirtualModelModelVariant1, global::Photoroom.EditImageGetVirtualModelModelVariant2>? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelModelVariant1? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelModelVariant1Preset? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelModelVariant1PresetName? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelModelVariant2? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelModelVariant2Custom? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelPose? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelQuality? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AnyOf<global::Photoroom.EditImageGetVirtualModelSceneVariant1, global::Photoroom.EditImageGetVirtualModelSceneVariant2>? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelSceneVariant1? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelSceneVariant1Preset? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelSceneVariant1PresetName? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelSceneVariant2? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelSceneVariant2Custom? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetVirtualModelSize? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.RemoveBackgroundResponse? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.RemoveBackgroundResponse2? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.RemoveBackgroundResponse3? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AccountDetailsV1Response? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AccountDetailsV1ResponseCredits? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AccountDetailsV1Response2? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AccountDetailsV1ResponseError? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AnyOf<global::Photoroom.AccountDetailsV2ResponseVariant1, global::Photoroom.AccountDetailsV2ResponseUsageBasedEnterprisePlan>? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AccountDetailsV2ResponseVariant1? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AccountDetailsV2ResponseVariant1Images? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AccountDetailsV2ResponseUsageBasedEnterprisePlan? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AccountDetailsV2ResponseUsageBasedEnterprisePlanBalance? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AccountDetailsV2Response2? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AccountDetailsV2ResponseError? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3Response? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseClothingItemDetection? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Photoroom.VisualQaV3ResponseClothingItemDetectionItem>? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseClothingItemDetectionItem? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseClothingItemDetectionItemCategory? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseMainGarment? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseMainGarmentType? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseMainGarmentColor? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseMainGarmentCategory? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Photoroom.VisualQaV3ResponseMainGarmentCategoryPathItem>? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseMainGarmentCategoryPathItem? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseMetadata? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseAiGenerated? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseHate? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseViolence? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseText? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseOverallImageQuality? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseHumanElements? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseIsEcommerceProduct? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseIsFoodOrBeverage? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseCropped? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseCroppedSubjectBoundingBox? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseShadowCastOverProduct? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseFashionFidelity? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseFoodFidelity? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3Response2? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3ResponseError? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3Response3? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3Response4? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaV3Response5? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponse? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseClothingItemDetection? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Photoroom.VisualQaResponseClothingItemDetectionItem>? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseClothingItemDetectionItem? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseClothingItemDetectionItemCategory? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseMetadata? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeatures? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesAiGenerated? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesHate? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesViolence? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesText? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesOverallImageQuality? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesHumanElements? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesIsEcommerceProduct? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesIsFoodOrBeverage? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesCropped? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesCroppedSubjectBoundingBox? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesShadowCastOverProduct? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesFashionFidelity? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseFeaturesFoodFidelity? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponse2? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponseError? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponse3? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponse4? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.VisualQaResponse5? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetResponse? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImageGetResponseError? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImagePostResponse? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.EditImagePostResponseError? Type161 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<byte[]>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Photoroom.AnyOf<string, global::System.Collections.Generic.List<global::Photoroom.VisualQaV3RequestFeaturesVariant2Item>>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Photoroom.VisualQaV3RequestFeaturesVariant2Item>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Photoroom.VisualQaRequestFeature>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Photoroom.VisualQaV3ResponseClothingItemDetectionItem>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Photoroom.VisualQaV3ResponseMainGarmentCategoryPathItem>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Photoroom.VisualQaResponseClothingItemDetectionItem>? ListType7 { get; set; }
    }
}