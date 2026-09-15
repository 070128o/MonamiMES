using System;
using System.Collections.Generic;
using MonamiMes.WinForms.Models;
using MonamiMes.WinForms.Repositories;

namespace MonamiMes.WinForms.Services
{
    /// <summary>
    /// UserMaster에 대한 비즈니스 유효성 검증 및 흐름 제어를 담당하는 Service 클래스입니다.
    /// UI 레이어는 DB를 직접 다루지 않고, 반드시 이 Service를 통해서만 데이터를 처리합니다.
    /// </summary>
    public class UserMasterService
    {
        private readonly UserMasterRepository _userMasterRepository;

        /// <summary>
        /// 비밀번호 최소 길이 (ex) 보안 정책상 4자 이상)
        /// </summary>
        private const int MinPasswordLength = 4;

        public UserMasterService()
        {
            _userMasterRepository = new UserMasterRepository();
        }

        /// <summary>
        /// 사용 중인 사용자 전체 목록을 조회합니다. (비밀번호는 조회되지 않음)
        /// </summary>
        public List<UserMasterDto> GetUserMasterList()
        {
            return _userMasterRepository.GetAll();
        }

        /// <summary>
        /// 새로운 사용자를 등록합니다. 등록 전 필수값 검증, 비밀번호 길이 검증,
        /// 중복 검증을 수행하고, 비밀번호를 해시 처리하여 저장합니다.
        /// </summary>
        /// <param name="user">등록할 사용자 정보. Password 프로퍼티에는 평문 비밀번호를 담아 전달합니다.</param>
        /// <exception cref="ArgumentException">필수값이 비어있거나, 비밀번호가 너무 짧거나, 이미 존재하는 로그인 아이디인 경우</exception>
        public void RegisterUserMaster(UserMasterDto user, string plainPassword)
        {
            // 1. 필수 입력값 검증
            if (string.IsNullOrWhiteSpace(user.LoginId))
            {
                throw new ArgumentException("로그인 아이디는 필수 입력 항목입니다.");
            }

            if (string.IsNullOrWhiteSpace(user.UserName))
            {
                throw new ArgumentException("사용자명은 필수 입력 항목입니다.");
            }

            // 2. 비밀번호 검증 (평문 기준으로 길이 체크 - 해시 처리 전에 검증해야 의미가 있음)
            if (string.IsNullOrWhiteSpace(plainPassword))
            {
                throw new ArgumentException("비밀번호는 필수 입력 항목입니다.");
            }

            if (plainPassword.Length < MinPasswordLength)
            {
                throw new ArgumentException($"비밀번호는 최소 {MinPasswordLength}자 이상이어야 합니다.");
            }

            // 3. 중복 등록 검증 (로그인 아이디 중복 여부)
            bool isDuplicate = _userMasterRepository.ExistsByLoginId(user.LoginId);

            if (isDuplicate)
            {
                throw new ArgumentException($"이미 존재하는 로그인 아이디입니다. (아이디: {user.LoginId})");
            }

            // 4. 비밀번호 해시 처리 후 등록 실행
            user.Password = UserMasterRepository.HashPassword(plainPassword);
            _userMasterRepository.Insert(user);
        }
    }
}