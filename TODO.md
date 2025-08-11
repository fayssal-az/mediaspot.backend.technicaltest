TODO

- Cacher stack trace en mode PROD
- Utiliser le Resul pattern pour remonter les erreurs métier plutôt que des exceptions
- il est peut être possible de refactorer la creation des trasncoding job entre audio et video
- on peut ajouter un check sur les presets
- qqes tests à faire passer

# =============================================================================

# EDGE CASES AND INTEGRATION TESTS

# =============================================================================

### ❌ Archive Asset with Active Transcode Jobs (should fail)

# @name ArchiveAssetWithActiveJobs

POST {{Mediaspot_Api_HostAddress}}/transcodejobs/video
Content-Type: application/json

{
"assetId": "{{validVideoAssetId}}",
"mediaFileId": "{{validMediaFileId}}",
"preset": "h264_720p"
}

###

# @name StartJobForArchiveTest

POST {{Mediaspot_Api_HostAddress}}/transcodejobs/{{ArchiveAssetWithActiveJobs.response.body.$.id}}/start

###

# @name ArchiveWithActiveJobsShouldFail

POST {{Mediaspot_Api_HostAddress}}/assets/{{validVideoAssetId}}/archive

# =============================================================================

# PERFORMANCE AND LOAD TESTS

# =============================================================================

### ✅ Bulk Create Video Assets

# @name BulkCreateVideoAssets1

POST {{Mediaspot_Api_HostAddress}}/assets/video
Content-Type: application/json

{
"externalId": "BULK_VIDEO_001",
"title": "Bulk Video 1",
"description": "Bulk creation test 1",
"language": "en",
"durationInSeconds": 60.0,
"filePath": "/media/bulk/video1.mp4",
"fileSizeInBytes": 52428800,
"videoCodec": "H.264",
"resolution": "1280x720",
"frameRate": 30.0
}

### ✅ Bulk Create Video Assets

# @name BulkCreateVideoAssets2

POST {{Mediaspot_Api_HostAddress}}/assets/video
Content-Type: application/json

{
"externalId": "BULK_VIDEO_002",
"title": "Bulk Video 2",
"description": "Bulk creation test 2",
"language": "en",
"durationInSeconds": 90.0,
"filePath": "/media/bulk/video2.mp4",
"fileSizeInBytes": 78643200,
"videoCodec": "H.264",
"resolution": "1920x1080",
"frameRate": 29.97
}

### ✅ Bulk Create Audio Assets

# @name BulkCreateAudioAssets1

POST {{Mediaspot_Api_HostAddress}}/assets/audio
Content-Type: application/json

{
"externalId": "BULK_AUDIO_001",
"title": "Bulk Audio 1",
"description": "Bulk audio creation test 1",
"language": "en",
"durationInSeconds": 240.0,
"filePath": "/media/bulk/audio1.mp3",
"fileSizeInBytes": 9830400,
"bitrate": 320,
"sampleRate": 44100,
"channels": "stereo"
}

### ✅ Multiple Transcode Jobs for Same Asset

# @name CreateMultipleTranscodeJobsPerf1

POST {{Mediaspot_Api_HostAddress}}/transcodejobs/video
Content-Type: application/json

{
"assetId": "{{BulkCreateVideoAssets1.response.body.$.Id}}",
"mediaFileId": "{{validMediaFileId}}",
"preset": "h264_720p"
}

### ✅ Multiple Transcode Jobs for Same Asset

# @name CreateMultipleTranscodeJobsPerf2

POST {{Mediaspot_Api_HostAddress}}/transcodejobs/video
Content-Type: application/json

{
"assetId": "{{BulkCreateVideoAssets1.response.body.$.Id}}",
"mediaFileId": "{{validMediaFileId}}",
"preset": "h264_1080p"
}

# =============================================================================

# BOUNDARY VALUE TESTS

# =============================================================================

### ❌ Create Asset with Maximum String Length + 1 (should fail)

# @name CreateAssetMaxStringLength

POST {{Mediaspot_Api_HostAddress}}/assets/video
Content-Type: application/json

{
"externalId": "MAX_LENGTH_TEST_000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000",
"title": "Maximum Length Test",
"description": "Testing maximum string length boundaries",
"language": "en",
"durationInSeconds": 60.0,
"filePath": "/media/test.mp4",
"fileSizeInBytes": 52428800,
"videoCodec": "H.264",
"resolution": "1280x720",
"frameRate": 30.0
}

### ❌ Create Asset with Zero Duration

# @name CreateAssetZeroDuration

POST {{Mediaspot_Api_HostAddress}}/assets/video
Content-Type: application/json

{
"externalId": "ZERO_DURATION_TEST",
"title": "Zero Duration Test",
"description": "Testing zero duration",
"language": "en",
"durationInSeconds": 0.0,
"filePath": "/media/test.mp4",
"fileSizeInBytes": 52428800,
"videoCodec": "H.264",
"resolution": "1280x720",
"frameRate": 30.0
}

### ❌ Create Asset with Maximum File Size

# @name CreateAssetMaxFileSize

POST {{Mediaspot_Api_HostAddress}}/assets/video
Content-Type: application/json

{
"externalId": "MAX_FILE_SIZE_TEST",
"title": "Max File Size Test",
"description": "Testing maximum file size",
"language": "en",
"durationInSeconds": 60.0,
"filePath": "/media/test.mp4",
"fileSizeInBytes": 9223372036854775807,
"videoCodec": "H.264",
"resolution": "1280x720",
"frameRate": 30.0
}

# =============================================================================

# SECURITY TESTS

# =============================================================================

### ❌ SQL Injection Attempt in Title

# @name SecuritySQLInjectionTitle

POST {{Mediaspot_Api_HostAddress}}/api/titles
Content-Type: application/json

{
"name": "'; DROP TABLE Titles; --",
"description": "SQL injection attempt",
"releaseDate": "2024-12-25T00:00:00Z",
"type": "Movie"
}

### ❌ XSS Attempt in Description

# @name SecurityXSSDescription

POST {{Mediaspot_Api_HostAddress}}/assets/video
Content-Type: application/json

{
"externalId": "XSS_TEST_001",
"title": "XSS Test",
"description": "<script>alert('XSS')</script>",
"language": "en",
"durationInSeconds": 60.0,
"filePath": "/media/test.mp4",
"fileSizeInBytes": 52428800,
"videoCodec": "H.264",
"resolution": "1280x720",
"frameRate": 30.0
}

### ❌ Path Traversal Attempt

# @name SecurityPathTraversal

POST {{Mediaspot_Api_HostAddress}}/assets/{{validVideoAssetId}}/files?path=../../../../etc/passwd&durationSeconds=60.0
Accept: application/json

# =============================================================================

# CONTENT TYPE AND ENCODING TESTS

# =============================================================================

### ❌ Wrong Content Type

# @name WrongContentType

POST {{Mediaspot_Api_HostAddress}}/assets/video
Content-Type: text/plain

{
"externalId": "WRONG_CONTENT_TYPE",
"title": "Wrong Content Type Test"
}

### ❌ Missing Content Type

# @name MissingContentType

POST {{Mediaspot_Api_HostAddress}}/assets/video

{
"externalId": "MISSING_CONTENT_TYPE",
"title": "Missing Content Type Test"
}

### ✅ Unicode Characters Test

# @name UnicodeCharactersTest

POST {{Mediaspot_Api_HostAddress}}/api/titles
Content-Type: application/json

{
"name": "测试标题 🎬 émojis ñ ü",
"description": "Unicode test: 中文, العربية, русский, 日本語",
"releaseDate": "2024-12-25T00:00:00Z",
"type": "Movie"
}

# =============================================================================

# END OF COMPREHENSIVE API TESTS

# =============================================================================
