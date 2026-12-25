-- ユーザー
select Id, -- 番号
  -- 名前
  Name,
  /* 区分 */ Kind
from Users -- 表
-- 条件
where Id = 1 -- 主キー
  /* 削除 */
  and Deleted = 0
  /* 状態 */ and Status = 1 /* 有効 */
